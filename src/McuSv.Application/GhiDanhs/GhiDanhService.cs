using McuSv.Application.Chung;
using McuSv.Application.HocSinhs;
using McuSv.Application.LopHocs;
using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.GhiDanhs;

public record GhiDanhInput(int HocSinhId, int LopHocId);

public record HocSinhTrongLop(
    int GhiDanhId, int HocSinhId, string MaHocSinh, string HoTen, int Khoi, string SdtPhuHuynh,
    DateOnly NgayGhiDanh, DateOnly? NgayKetThuc, TrangThaiGhiDanh TrangThai);

public record UngVien(int Id, string MaHocSinh, string HoTen, int Khoi, string TruongHoc);

public record LopCuaToi(int LopHocId, string MaLop, string TenLop, string TenGiaoVien, List<LichHocDong> LichHocs, DateOnly NgayGhiDanh);

public class GhiDanhService(ISvDb db, IDongHo dongHo, NhatKyService nhatKy)
{
    /// <summary>
    /// Ghi danh học sinh vào lớp. Các quy tắc được kiểm tra theo thứ tự (xem bảng quyết định trong báo cáo):
    /// R1. Học sinh phải tồn tại và chưa bị xóa.
    /// R2. Học sinh phải ở trạng thái Đang học (không nhận học sinh Bảo lưu hoặc Nghỉ học).
    /// R3. Lớp phải tồn tại và đang mở.
    /// R4. Học sinh chưa có ghi danh Đang học trong lớp này.
    /// R5. Số học sinh đang học của lớp phải nhỏ hơn sĩ số tối đa.
    /// </summary>
    public async Task<KetQua<HocSinhTrongLop>> GhiDanhAsync(GhiDanhInput input, NguoiDungHienTai nd)
    {
        var hs = await db.HocSinhs.FirstOrDefaultAsync(x => x.Id == input.HocSinhId && !x.DaXoa);
        if (hs is null) return KetQua<HocSinhTrongLop>.That("Không tìm thấy học sinh.");
        if (hs.TrangThai != TrangThaiHocSinh.DangHoc)
            return KetQua<HocSinhTrongLop>.That($"Học sinh đang ở trạng thái {HocSinhService.TenTrangThai(hs.TrangThai)}, không thể ghi danh.");

        var lop = await db.LopHocs.FirstOrDefaultAsync(x => x.Id == input.LopHocId);
        if (lop is null) return KetQua<HocSinhTrongLop>.That("Không tìm thấy lớp học.");
        if (lop.TrangThai != TrangThaiLop.DangMo)
            return KetQua<HocSinhTrongLop>.That($"Lớp {lop.MaLop} đang ở trạng thái {LopHocService.TenTrangThai(lop.TrangThai)}, chỉ ghi danh được khi lớp đang mở.");

        if (await db.GhiDanhs.AnyAsync(g => g.HocSinhId == hs.Id && g.LopHocId == lop.Id && g.TrangThai == TrangThaiGhiDanh.DangHoc))
            return KetQua<HocSinhTrongLop>.That($"Học sinh {hs.MaHocSinh} đã có trong lớp {lop.MaLop}.");

        var siSo = await db.GhiDanhs.CountAsync(g => g.LopHocId == lop.Id && g.TrangThai == TrangThaiGhiDanh.DangHoc);
        if (siSo >= lop.SiSoToiDa)
            return KetQua<HocSinhTrongLop>.That($"Lớp {lop.MaLop} đã đủ sĩ số ({siSo}/{lop.SiSoToiDa}).");

        var gd = new GhiDanh { HocSinhId = hs.Id, LopHocId = lop.Id, NgayGhiDanh = dongHo.HomNay, TrangThai = TrangThaiGhiDanh.DangHoc };
        db.GhiDanhs.Add(gd);
        nhatKy.Ghi(nd, "Ghi danh", "Ghi danh", $"{hs.MaHocSinh} – {hs.HoTen} vào lớp {lop.MaLop}");
        await db.SaveChangesAsync();
        return KetQua<HocSinhTrongLop>.Ok(Dong(gd, hs));
    }

    /// <summary>Kết thúc ghi danh: học sinh nghỉ giữa chừng (Đã nghỉ) hoặc học xong (Hoàn thành). Chỗ trong lớp được giải phóng.</summary>
    public async Task<KetQua> KetThucAsync(int ghiDanhId, TrangThaiGhiDanh trangThai, NguoiDungHienTai nd)
    {
        if (trangThai == TrangThaiGhiDanh.DangHoc) return KetQua.That("Trạng thái kết thúc không hợp lệ.");
        var gd = await db.GhiDanhs.Include(g => g.HocSinh).Include(g => g.LopHoc).FirstOrDefaultAsync(g => g.Id == ghiDanhId);
        if (gd is null) return KetQua.That("Không tìm thấy ghi danh.");
        if (gd.TrangThai != TrangThaiGhiDanh.DangHoc) return KetQua.That("Ghi danh này đã kết thúc trước đó.");
        gd.TrangThai = trangThai;
        gd.NgayKetThuc = dongHo.HomNay;
        nhatKy.Ghi(nd, "Kết thúc ghi danh", "Ghi danh", $"{gd.HocSinh!.MaHocSinh} rời lớp {gd.LopHoc!.MaLop}");
        await db.SaveChangesAsync();
        return KetQua.Ok();
    }

    /// <summary>Danh sách học sinh của lớp. Mặc định chỉ lấy học sinh đang học.</summary>
    public async Task<List<HocSinhTrongLop>?> DanhSachTheoLopAsync(int lopId, NguoiDungHienTai nd, bool caDaNghi = false)
    {
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId);
        if (lop is null || !LopHocService.DuocXem(lop, nd)) return null;
        var q = db.GhiDanhs.AsNoTracking().Include(g => g.HocSinh).Where(g => g.LopHocId == lopId);
        if (!caDaNghi) q = q.Where(g => g.TrangThai == TrangThaiGhiDanh.DangHoc);
        var ds = await q.ToListAsync();
        return ds.OrderBy(g => g.TrangThai).ThenBy(g => g.HocSinh!.HoTen.Split(' ').Last()).ThenBy(g => g.HocSinh!.HoTen)
                 .Select(g => Dong(g, g.HocSinh!)).ToList();
    }

    /// <summary>Học sinh có thể thêm vào lớp: đang học, chưa xóa, chưa có trong lớp.</summary>
    public async Task<List<UngVien>> UngVienAsync(int lopId, string? tuKhoa)
    {
        var dangTrongLop = db.GhiDanhs.Where(g => g.LopHocId == lopId && g.TrangThai == TrangThaiGhiDanh.DangHoc).Select(g => g.HocSinhId);
        var q = db.HocSinhs.AsNoTracking().Where(h => !h.DaXoa && h.TrangThai == TrangThaiHocSinh.DangHoc && !dangTrongLop.Contains(h.Id));
        if (!string.IsNullOrWhiteSpace(tuKhoa)) q = q.Where(h => h.HoTen.Contains(tuKhoa.Trim()) || h.MaHocSinh.Contains(tuKhoa.Trim()));
        return await q.OrderBy(h => h.MaHocSinh).Take(30).Select(h => new UngVien(h.Id, h.MaHocSinh, h.HoTen, h.Khoi, h.TruongHoc)).ToListAsync();
    }

    /// <summary>Các lớp mà học sinh đang học (dùng cho tài khoản học sinh).</summary>
    public async Task<List<LopCuaToi>> LopCuaHocSinhAsync(int hocSinhId)
    {
        var ds = await db.GhiDanhs.AsNoTracking()
            .Include(g => g.LopHoc!).ThenInclude(l => l.GiaoVien)
            .Include(g => g.LopHoc!).ThenInclude(l => l.LichHocs)
            .Where(g => g.HocSinhId == hocSinhId && g.TrangThai == TrangThaiGhiDanh.DangHoc)
            .ToListAsync();
        return ds.Select(g => new LopCuaToi(g.LopHocId, g.LopHoc!.MaLop, g.LopHoc.TenLop, g.LopHoc.GiaoVien?.HoTen ?? "",
            g.LopHoc.LichHocs.OrderBy(c => c.Thu).Select(c => new LichHocDong(c.Thu, c.GioBatDau, c.GioKetThuc)).ToList(), g.NgayGhiDanh)).ToList();
    }

    private static HocSinhTrongLop Dong(GhiDanh g, HocSinh h) =>
        new(g.Id, h.Id, h.MaHocSinh, h.HoTen, h.Khoi, h.SdtPhuHuynh, g.NgayGhiDanh, g.NgayKetThuc, g.TrangThai);
}
