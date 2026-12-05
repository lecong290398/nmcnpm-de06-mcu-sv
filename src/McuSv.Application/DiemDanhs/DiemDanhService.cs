using McuSv.Application.Chung;
using McuSv.Application.LopHocs;
using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.DiemDanhs;

public record DongDiemDanhInput(int HocSinhId, bool CoMat, string? GhiChu);

public record LuuDiemDanhInput(int LopHocId, DateOnly Ngay, List<DongDiemDanhInput>? DanhSach);

public record DongBuoiHoc(int HocSinhId, string MaHocSinh, string HoTen, bool? CoMat, string GhiChu);

public record BuoiHoc(int LopHocId, string MaLop, string TenLop, DateOnly Ngay, bool LaNgayHoc, bool DaDiemDanh, bool DuocSua, string? LyDoKhongSua, List<DongBuoiHoc> HocSinhs);

public record DongBaoCao(int HocSinhId, string MaHocSinh, string HoTen, int SoBuoi, int CoMat, int Vang, double TiLe);

public record BaoCaoChuyenCan(int LopHocId, string MaLop, DateOnly TuNgay, DateOnly DenNgay, int SoBuoiDaDiemDanh, double TiLeChung, List<DongBaoCao> HocSinhs);

public record LichSuDiemDanh(DateOnly Ngay, string MaLop, string TenLop, bool CoMat, string GhiChu);

public class DiemDanhService(ISvDb db, IDongHo dongHo, NhatKyService nhatKy)
{
    /// <summary>Giáo viên chỉ được điểm danh hoặc sửa điểm danh trong vòng 7 ngày; quản trị không giới hạn.</summary>
    public const int SoNgaySuaToiDa = 7;

    /// <summary>
    /// Kiểm tra một buổi có được điểm danh hay không. Trả về null nếu được, ngược lại là lý do.
    /// D1. Người dùng là quản trị hoặc giáo viên phụ trách lớp.
    /// D2. Lớp đang ở trạng thái Đang mở.
    /// D3. Ngày điểm danh không ở tương lai.
    /// D4. Ngày đó có lịch học của lớp.
    /// D5. Với giáo viên: ngày điểm danh không cũ hơn 7 ngày.
    /// </summary>
    public string? KiemTraBuoi(LopHoc lop, DateOnly ngay, NguoiDungHienTai nd)
    {
        if (!LopHocService.DuocXem(lop, nd)) return "Bạn không phụ trách lớp này.";
        if (lop.TrangThai != TrangThaiLop.DangMo) return $"Lớp đang ở trạng thái {LopHocService.TenTrangThai(lop.TrangThai)}, không điểm danh được.";
        var homNay = dongHo.HomNay;
        if (ngay > homNay) return "Không điểm danh cho ngày ở tương lai.";
        if (lop.LichHocs.All(c => c.Thu != LichHoc.ThuCua(ngay))) return "Ngày này lớp không có lịch học.";
        if (nd.VaiTro == VaiTro.GiaoVien && ngay < homNay.AddDays(-SoNgaySuaToiDa))
            return $"Giáo viên chỉ được điểm danh trong vòng {SoNgaySuaToiDa} ngày. Liên hệ quản trị để sửa buổi cũ hơn.";
        return null;
    }

    /// <summary>Lấy danh sách học sinh của một buổi kèm kết quả đã điểm danh (nếu có).</summary>
    public async Task<KetQua<BuoiHoc>> LayBuoiAsync(int lopId, DateOnly ngay, NguoiDungHienTai nd)
    {
        var lop = await db.LopHocs.AsNoTracking().Include(l => l.LichHocs).FirstOrDefaultAsync(l => l.Id == lopId);
        if (lop is null || !LopHocService.DuocXem(lop, nd)) return KetQua<BuoiHoc>.That("Không tìm thấy lớp học.");

        var hss = await HocSinhCuaBuoiAsync(lopId, ngay);
        var daCo = await db.DiemDanhs.AsNoTracking().Where(d => d.LopHocId == lopId && d.Ngay == ngay).ToListAsync();
        var lyDo = KiemTraBuoi(lop, ngay, nd);
        var dong = hss.Select(h =>
        {
            var d = daCo.FirstOrDefault(x => x.HocSinhId == h.Id);
            return new DongBuoiHoc(h.Id, h.MaHocSinh, h.HoTen, d?.CoMat, d?.GhiChu ?? "");
        }).ToList();
        return KetQua<BuoiHoc>.Ok(new BuoiHoc(lop.Id, lop.MaLop, lop.TenLop, ngay,
            lop.LichHocs.Any(c => c.Thu == LichHoc.ThuCua(ngay)), daCo.Count > 0, lyDo is null, lyDo, dong));
    }

    /// <summary>
    /// Lưu điểm danh cả lớp cho một buổi. Học sinh đã có kết quả thì cập nhật, chưa có thì thêm mới,
    /// nên điểm danh lại không tạo bản ghi trùng.
    /// D6. Mỗi học sinh trong danh sách phải đang học trong lớp vào ngày đó.
    /// </summary>
    public async Task<KetQua<int>> LuuAsync(LuuDiemDanhInput input, NguoiDungHienTai nd)
    {
        var lop = await db.LopHocs.Include(l => l.LichHocs).FirstOrDefaultAsync(l => l.Id == input.LopHocId);
        if (lop is null) return KetQua<int>.That("Không tìm thấy lớp học.");
        if (KiemTraBuoi(lop, input.Ngay, nd) is { } loi) return KetQua<int>.That(loi);
        if (input.DanhSach is not { Count: > 0 }) return KetQua<int>.That("Danh sách điểm danh đang trống.");
        if (input.DanhSach.GroupBy(x => x.HocSinhId).Any(g => g.Count() > 1)) return KetQua<int>.That("Một học sinh xuất hiện hai lần trong danh sách.");

        var hopLe = (await HocSinhCuaBuoiAsync(lop.Id, input.Ngay)).ToDictionary(h => h.Id);
        var sai = input.DanhSach.FirstOrDefault(x => !hopLe.ContainsKey(x.HocSinhId));
        if (sai is not null) return KetQua<int>.That($"Học sinh mã số {sai.HocSinhId} không học lớp {lop.MaLop} vào ngày này.");

        var daCo = await db.DiemDanhs.Where(d => d.LopHocId == lop.Id && d.Ngay == input.Ngay).ToListAsync();
        foreach (var x in input.DanhSach)
        {
            var d = daCo.FirstOrDefault(z => z.HocSinhId == x.HocSinhId);
            if (d is null)
            {
                d = new DiemDanh { LopHocId = lop.Id, HocSinhId = x.HocSinhId, Ngay = input.Ngay };
                db.DiemDanhs.Add(d);
            }
            d.CoMat = x.CoMat;
            d.GhiChu = (x.GhiChu ?? "").Trim() is { Length: > 200 } g ? g[..200] : (x.GhiChu ?? "").Trim();
            d.NguoiDiemDanhId = nd.Id;
            d.ThoiGianCapNhat = dongHo.BayGio;
        }
        var vang = input.DanhSach.Count(x => !x.CoMat);
        nhatKy.Ghi(nd, daCo.Count > 0 ? "Sửa điểm danh" : "Điểm danh", "Điểm danh",
            $"Lớp {lop.MaLop} ngày {input.Ngay:dd/MM/yyyy}: {input.DanhSach.Count - vang} có mặt, {vang} vắng");
        await db.SaveChangesAsync();
        return KetQua<int>.Ok(input.DanhSach.Count);
    }

    /// <summary>Báo cáo chuyên cần của lớp trong khoảng ngày: số buổi có mặt, vắng và tỉ lệ có mặt của từng học sinh.</summary>
    public async Task<KetQua<BaoCaoChuyenCan>> BaoCaoLopAsync(int lopId, DateOnly tuNgay, DateOnly denNgay, NguoiDungHienTai nd)
    {
        if (tuNgay > denNgay) return KetQua<BaoCaoChuyenCan>.That("Từ ngày phải trước hoặc bằng đến ngày.");
        var lop = await db.LopHocs.AsNoTracking().FirstOrDefaultAsync(l => l.Id == lopId);
        if (lop is null || !LopHocService.DuocXem(lop, nd)) return KetQua<BaoCaoChuyenCan>.That("Không tìm thấy lớp học.");

        var ds = await db.DiemDanhs.AsNoTracking().Include(d => d.HocSinh)
            .Where(d => d.LopHocId == lopId && d.Ngay >= tuNgay && d.Ngay <= denNgay).ToListAsync();
        var dong = ds.GroupBy(d => d.HocSinhId).Select(g =>
        {
            var h = g.First().HocSinh!;
            var coMat = g.Count(d => d.CoMat);
            return new DongBaoCao(h.Id, h.MaHocSinh, h.HoTen, g.Count(), coMat, g.Count() - coMat, TiLe(coMat, g.Count()));
        }).OrderBy(x => x.TiLe).ThenBy(x => x.MaHocSinh).ToList();
        var soBuoi = ds.Select(d => d.Ngay).Distinct().Count();
        return KetQua<BaoCaoChuyenCan>.Ok(new BaoCaoChuyenCan(lop.Id, lop.MaLop, tuNgay, denNgay, soBuoi,
            TiLe(ds.Count(d => d.CoMat), ds.Count), dong));
    }

    /// <summary>Lịch sử điểm danh của một học sinh (học sinh tự xem).</summary>
    public async Task<List<LichSuDiemDanh>> LichSuHocSinhAsync(int hocSinhId, int soNgay = 90)
    {
        var tu = dongHo.HomNay.AddDays(-soNgay);
        var ds = await db.DiemDanhs.AsNoTracking().Where(d => d.HocSinhId == hocSinhId && d.Ngay >= tu)
            .Join(db.LopHocs, d => d.LopHocId, l => l.Id, (d, l) => new { d.Ngay, l.MaLop, l.TenLop, d.CoMat, d.GhiChu })
            .ToListAsync();
        return ds.OrderByDescending(x => x.Ngay).Select(x => new LichSuDiemDanh(x.Ngay, x.MaLop, x.TenLop, x.CoMat, x.GhiChu)).ToList();
    }

    public static double TiLe(int coMat, int tong) => tong == 0 ? 0 : Math.Round(coMat * 100.0 / tong, 1);

    // Học sinh thuộc buổi học: ghi danh đang học (hoặc đã kết thúc sau ngày đó) và ghi danh từ trước hoặc đúng ngày đó
    private async Task<List<HocSinh>> HocSinhCuaBuoiAsync(int lopId, DateOnly ngay)
    {
        var ds = await db.GhiDanhs.AsNoTracking().Include(g => g.HocSinh)
            .Where(g => g.LopHocId == lopId && g.NgayGhiDanh <= ngay
                        && (g.TrangThai == TrangThaiGhiDanh.DangHoc || (g.NgayKetThuc != null && g.NgayKetThuc > ngay)))
            .Select(g => g.HocSinh!).ToListAsync();
        return ds.DistinctBy(h => h.Id).OrderBy(h => h.HoTen.Substring(h.HoTen.LastIndexOf(' ') + 1)).ThenBy(h => h.HoTen).ToList();
    }
}
