using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.LopHocs;

public record LichHocInput(int Thu, TimeOnly GioBatDau, TimeOnly GioKetThuc);

public record LopHocInput(string? MaLop, string? TenLop, int Khoi, int GiaoVienId, int SiSoToiDa, List<LichHocInput>? LichHocs);

public record LichHocDong(int Thu, TimeOnly GioBatDau, TimeOnly GioKetThuc);

public record LopHocDong(
    int Id, string MaLop, string TenLop, int Khoi, int GiaoVienId, string TenGiaoVien,
    int SiSoToiDa, int SiSoHienTai, TrangThaiLop TrangThai, List<LichHocDong> LichHocs);

public record GiaoVienDong(int Id, string HoTen, string TenDangNhap);

public class LopHocService(ISvDb db, IDongHo dongHo, NhatKyService nhatKy)
{
    public const int SiSoNhoNhat = 1, SiSoLonNhat = 100;

    /// <summary>
    /// Quy tắc dữ liệu lớp: mã và tên lớp bắt buộc; khối 10–12; sĩ số tối đa 1–100;
    /// giáo viên phải là tài khoản vai trò Giáo viên còn hoạt động;
    /// mỗi ca học: thứ 2–8 (8 là Chủ nhật), giờ bắt đầu trước giờ kết thúc; một lớp không có hai ca cùng thứ.
    /// </summary>
    public async Task<string?> KiemTraAsync(LopHocInput x, int? lopId = null)
    {
        if (string.IsNullOrWhiteSpace(x.MaLop)) return "Vui lòng nhập mã lớp.";
        if (string.IsNullOrWhiteSpace(x.TenLop)) return "Vui lòng nhập tên lớp.";
        if (x.Khoi < 10 || x.Khoi > 12) return "Khối lớp phải từ 10 đến 12.";
        if (x.SiSoToiDa < SiSoNhoNhat || x.SiSoToiDa > SiSoLonNhat) return $"Sĩ số tối đa phải từ {SiSoNhoNhat} đến {SiSoLonNhat}.";

        var ma = x.MaLop.Trim().ToUpperInvariant();
        if (await db.LopHocs.AnyAsync(l => l.MaLop == ma && l.Id != (lopId ?? 0)))
            return $"Mã lớp {ma} đã tồn tại.";

        var gv = await db.NguoiDungs.FirstOrDefaultAsync(n => n.Id == x.GiaoVienId);
        if (gv is null || gv.VaiTro != VaiTro.GiaoVien || gv.BiKhoa) return "Giáo viên phụ trách không hợp lệ.";

        var lich = x.LichHocs ?? [];
        if (lich.Count == 0) return "Lớp phải có ít nhất một ca học trong tuần.";
        foreach (var c in lich)
        {
            if (c.Thu < 2 || c.Thu > 8) return "Thứ trong lịch học không hợp lệ.";
            if (c.GioBatDau >= c.GioKetThuc) return "Giờ bắt đầu phải trước giờ kết thúc.";
        }
        if (lich.GroupBy(c => c.Thu).Any(g => g.Count() > 1)) return "Một lớp không được có hai ca học trong cùng một thứ.";

        if (lopId is { } id)
        {
            var dangHoc = await DemSiSoAsync(id);
            if (x.SiSoToiDa < dangHoc) return $"Lớp đang có {dangHoc} học sinh, sĩ số tối đa không được nhỏ hơn số này.";
        }
        return null;
    }

    /// <summary>Số học sinh đang học trong lớp (số ghi danh ở trạng thái Đang học).</summary>
    public Task<int> DemSiSoAsync(int lopId) =>
        db.GhiDanhs.CountAsync(g => g.LopHocId == lopId && g.TrangThai == TrangThaiGhiDanh.DangHoc);

    /// <summary>Danh sách lớp. Giáo viên chỉ thấy lớp mình phụ trách.</summary>
    public async Task<List<LopHocDong>> DanhSachAsync(NguoiDungHienTai nd, TrangThaiLop? trangThai = null)
    {
        var q = db.LopHocs.AsNoTracking().Include(l => l.GiaoVien).Include(l => l.LichHocs).AsQueryable();
        if (nd.VaiTro == VaiTro.GiaoVien) q = q.Where(l => l.GiaoVienId == nd.Id);
        else if (nd.VaiTro == VaiTro.HocSinh) return [];
        if (trangThai is { } tt) q = q.Where(l => l.TrangThai == tt);
        var ds = await q.OrderBy(l => l.Khoi).ThenBy(l => l.MaLop).ToListAsync();
        var kq = new List<LopHocDong>();
        foreach (var l in ds) kq.Add(Dong(l, await DemSiSoAsync(l.Id)));
        return kq;
    }

    public async Task<LopHocDong?> ChiTietAsync(int id, NguoiDungHienTai nd)
    {
        var l = await db.LopHocs.AsNoTracking().Include(x => x.GiaoVien).Include(x => x.LichHocs).FirstOrDefaultAsync(x => x.Id == id);
        if (l is null || !DuocXem(l, nd)) return null;
        return Dong(l, await DemSiSoAsync(id));
    }

    public static bool DuocXem(LopHoc l, NguoiDungHienTai nd) =>
        nd.VaiTro == VaiTro.QuanTri || (nd.VaiTro == VaiTro.GiaoVien && l.GiaoVienId == nd.Id);

    public async Task<KetQua<LopHocDong>> ThemAsync(LopHocInput x, NguoiDungHienTai nd)
    {
        if (await KiemTraAsync(x) is { } loi) return KetQua<LopHocDong>.That(loi);
        var l = new LopHoc { NgayTao = dongHo.BayGio, TrangThai = TrangThaiLop.Nhap };
        GanDuLieu(l, x);
        db.LopHocs.Add(l);
        nhatKy.Ghi(nd, "Thêm", "Lớp học", $"{l.MaLop} – {l.TenLop}");
        await db.SaveChangesAsync();
        return KetQua<LopHocDong>.Ok((await ChiTietAsync(l.Id, nd))!);
    }

    public async Task<KetQua<LopHocDong>> SuaAsync(int id, LopHocInput x, NguoiDungHienTai nd)
    {
        var l = await db.LopHocs.Include(z => z.LichHocs).FirstOrDefaultAsync(z => z.Id == id);
        if (l is null) return KetQua<LopHocDong>.That("Không tìm thấy lớp học.");
        if (await KiemTraAsync(x, id) is { } loi) return KetQua<LopHocDong>.That(loi);
        db.LichHocs.RemoveRange(l.LichHocs);
        l.LichHocs.Clear();
        GanDuLieu(l, x);
        nhatKy.Ghi(nd, "Sửa", "Lớp học", $"{l.MaLop} – {l.TenLop}");
        await db.SaveChangesAsync();
        return KetQua<LopHocDong>.Ok((await ChiTietAsync(l.Id, nd))!);
    }

    /// <summary>
    /// Chuyển trạng thái lớp. Lớp đã đóng thì không mở lại được (muốn học tiếp phải tạo lớp mới).
    /// </summary>
    public async Task<KetQua> DoiTrangThaiAsync(int id, TrangThaiLop moi, NguoiDungHienTai nd)
    {
        var l = await db.LopHocs.FirstOrDefaultAsync(z => z.Id == id);
        if (l is null) return KetQua.That("Không tìm thấy lớp học.");
        if (l.TrangThai == moi) return KetQua.Ok();
        if (l.TrangThai == TrangThaiLop.DaDong) return KetQua.That("Lớp đã đóng, không thể chuyển sang trạng thái khác.");
        if (moi == TrangThaiLop.Nhap) return KetQua.That("Không thể đưa lớp về trạng thái nháp.");
        var cu = l.TrangThai;
        l.TrangThai = moi;
        if (moi == TrangThaiLop.DaDong)
        {
            // Đóng lớp: học sinh đang học được ghi nhận là đã hoàn thành khóa
            foreach (var gd in await db.GhiDanhs.Where(g => g.LopHocId == id && g.TrangThai == TrangThaiGhiDanh.DangHoc).ToListAsync())
            {
                gd.TrangThai = TrangThaiGhiDanh.HoanThanh;
                gd.NgayKetThuc = dongHo.HomNay;
            }
        }
        nhatKy.Ghi(nd, "Đổi trạng thái", "Lớp học", $"{l.MaLop}: {TenTrangThai(cu)} sang {TenTrangThai(moi)}");
        await db.SaveChangesAsync();
        return KetQua.Ok();
    }

    /// <summary>Chỉ xóa được lớp nháp chưa có học sinh. Lớp đã hoạt động thì chuyển sang Đã đóng để giữ lịch sử.</summary>
    public async Task<KetQua> XoaAsync(int id, NguoiDungHienTai nd)
    {
        var l = await db.LopHocs.FirstOrDefaultAsync(z => z.Id == id);
        if (l is null) return KetQua.That("Không tìm thấy lớp học.");
        if (l.TrangThai != TrangThaiLop.Nhap || await DemSiSoAsync(id) > 0)
            return KetQua.That("Chỉ xóa được lớp ở trạng thái nháp và chưa có học sinh. Hãy chuyển lớp sang Đã đóng.");
        db.LopHocs.Remove(l);
        nhatKy.Ghi(nd, "Xóa", "Lớp học", $"{l.MaLop} – {l.TenLop}");
        await db.SaveChangesAsync();
        return KetQua.Ok();
    }

    public Task<List<GiaoVienDong>> DanhSachGiaoVienAsync() =>
        db.NguoiDungs.AsNoTracking().Where(n => n.VaiTro == VaiTro.GiaoVien && !n.BiKhoa)
            .OrderBy(n => n.HoTen).Select(n => new GiaoVienDong(n.Id, n.HoTen, n.TenDangNhap)).ToListAsync();

    public static string TenTrangThai(TrangThaiLop t) => t switch
    {
        TrangThaiLop.Nhap => "Nháp",
        TrangThaiLop.DangMo => "Đang mở",
        TrangThaiLop.TamDung => "Tạm dừng",
        _ => "Đã đóng"
    };

    private static void GanDuLieu(LopHoc l, LopHocInput x)
    {
        l.MaLop = x.MaLop!.Trim().ToUpperInvariant();
        l.TenLop = x.TenLop!.Trim();
        l.Khoi = x.Khoi;
        l.GiaoVienId = x.GiaoVienId;
        l.SiSoToiDa = x.SiSoToiDa;
        foreach (var c in x.LichHocs!.OrderBy(c => c.Thu))
            l.LichHocs.Add(new LichHoc { Thu = c.Thu, GioBatDau = c.GioBatDau, GioKetThuc = c.GioKetThuc });
    }

    private static LopHocDong Dong(LopHoc l, int siSo) => new(
        l.Id, l.MaLop, l.TenLop, l.Khoi, l.GiaoVienId, l.GiaoVien?.HoTen ?? "", l.SiSoToiDa, siSo, l.TrangThai,
        l.LichHocs.OrderBy(c => c.Thu).Select(c => new LichHocDong(c.Thu, c.GioBatDau, c.GioKetThuc)).ToList());
}
