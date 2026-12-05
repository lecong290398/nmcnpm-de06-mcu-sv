using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.DiemDanhs;

public record BuoiHomNay(int LopHocId, string MaLop, string TenLop, TimeOnly GioBatDau, TimeOnly GioKetThuc, bool DaDiemDanh);

public record SoLieuTongQuan(int SoHocSinhDangHoc, int SoLopDangMo, double TiLeChuyenCan30Ngay, int SoLuotVang30Ngay, List<BuoiHomNay> BuoiHomNay);

/// <summary>Số liệu cho trang Tổng quan. Giáo viên chỉ thấy số liệu các lớp mình phụ trách.</summary>
public class TongQuanService(ISvDb db, IDongHo dongHo)
{
    public async Task<SoLieuTongQuan> LayAsync(NguoiDungHienTai nd)
    {
        var homNay = dongHo.HomNay;
        var lopQ = db.LopHocs.AsNoTracking().Where(l => l.TrangThai == TrangThaiLop.DangMo);
        if (nd.VaiTro == VaiTro.GiaoVien) lopQ = lopQ.Where(l => l.GiaoVienId == nd.Id);
        var lops = await lopQ.Include(l => l.LichHocs).ToListAsync();
        var lopIds = lops.Select(l => l.Id).ToList();

        var soHs = nd.VaiTro == VaiTro.QuanTri
            ? await db.HocSinhs.CountAsync(h => !h.DaXoa && h.TrangThai == TrangThaiHocSinh.DangHoc)
            : await db.GhiDanhs.Where(g => lopIds.Contains(g.LopHocId) && g.TrangThai == TrangThaiGhiDanh.DangHoc).Select(g => g.HocSinhId).Distinct().CountAsync();

        var tu = homNay.AddDays(-30);
        var dd = await db.DiemDanhs.AsNoTracking().Where(d => lopIds.Contains(d.LopHocId) && d.Ngay >= tu && d.Ngay <= homNay)
            .Select(d => new { d.CoMat }).ToListAsync();

        var thu = LichHoc.ThuCua(homNay);
        var daDiemDanh = await db.DiemDanhs.Where(d => lopIds.Contains(d.LopHocId) && d.Ngay == homNay).Select(d => d.LopHocId).Distinct().ToListAsync();
        var buoi = lops.SelectMany(l => l.LichHocs.Where(c => c.Thu == thu)
                .Select(c => new BuoiHomNay(l.Id, l.MaLop, l.TenLop, c.GioBatDau, c.GioKetThuc, daDiemDanh.Contains(l.Id))))
            .OrderBy(b => b.GioBatDau).ToList();

        return new SoLieuTongQuan(soHs, lops.Count, DiemDanhService.TiLe(dd.Count(x => x.CoMat), dd.Count), dd.Count(x => !x.CoMat), buoi);
    }
}
