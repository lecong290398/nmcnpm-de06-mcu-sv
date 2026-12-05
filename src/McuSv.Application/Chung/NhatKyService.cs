using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.Chung;

/// <summary>Ghi nhật ký thao tác. Bản ghi được lưu cùng lần SaveChanges của thao tác chính.</summary>
public class NhatKyService(ISvDb db, IDongHo dongHo)
{
    public void Ghi(NguoiDungHienTai? nd, string hanhDong, string doiTuong, string moTa) =>
        db.NhatKys.Add(new NhatKy
        {
            ThoiGian = dongHo.BayGio,
            NguoiDungId = nd?.Id,
            TenNguoiDung = nd?.HoTen ?? "Hệ thống",
            HanhDong = hanhDong,
            DoiTuong = doiTuong,
            MoTa = moTa.Length > 500 ? moTa[..500] : moTa
        });

    public void Ghi(NguoiDung nd, string hanhDong, string doiTuong, string moTa) =>
        Ghi(new NguoiDungHienTai(nd.Id, nd.HoTen, nd.VaiTro, nd.HocSinhId), hanhDong, doiTuong, moTa);

    public Task<List<NhatKy>> DanhSachAsync(int soDong = 200) =>
        db.NhatKys.AsNoTracking().OrderByDescending(x => x.Id).Take(soDong).ToListAsync();
}
