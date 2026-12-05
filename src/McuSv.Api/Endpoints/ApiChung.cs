using System.Security.Claims;
using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using McuSv.Domain;

namespace McuSv.Api.Endpoints;

public static class ApiChung
{
    public const string ChiQuanTri = "ChiQuanTri";
    public const string NhanVien = "NhanVien";      // Quản trị hoặc Giáo viên

    /// <summary>Đọc người dùng hiện tại từ cookie đăng nhập.</summary>
    public static NguoiDungHienTai NguoiDung(this ClaimsPrincipal u)
    {
        var id = int.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var vaiTro = Enum.Parse<VaiTro>(u.FindFirstValue(ClaimTypes.Role)!);
        var hs = u.FindFirstValue("hoc_sinh_id");
        return new NguoiDungHienTai(id, u.FindFirstValue(ClaimTypes.Name) ?? "", vaiTro, hs is null ? null : int.Parse(hs));
    }

    /// <summary>Đổi kết quả nghiệp vụ thành phản hồi HTTP: 200 nếu thành công, 400 kèm thông báo lỗi nếu thất bại.</summary>
    public static IResult TraVe(this KetQua kq) =>
        kq.ThanhCong ? Results.Ok(new { thanhCong = true }) : Results.BadRequest(new { loi = kq.Loi });

    public static IResult TraVe<T>(this KetQua<T> kq) =>
        kq.ThanhCong ? Results.Ok(kq.DuLieu) : Results.BadRequest(new { loi = kq.Loi });
}
