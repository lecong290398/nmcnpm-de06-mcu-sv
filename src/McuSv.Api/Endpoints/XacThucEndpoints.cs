using System.Security.Claims;
using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace McuSv.Api.Endpoints;

public record DangNhapRequest(string? TenDangNhap, string? MatKhau);

public static class XacThucEndpoints
{
    public static void MapXacThuc(this WebApplication app)
    {
        var g = app.MapGroup("/api/xac-thuc");

        g.MapPost("/dang-nhap", async (DangNhapRequest req, XacThucService sv, HttpContext http) =>
        {
            var kq = await sv.DangNhapAsync(req.TenDangNhap, req.MatKhau);
            if (!kq.ThanhCong) return Results.BadRequest(new { loi = kq.Loi });

            var nd = kq.DuLieu!;
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, nd.Id.ToString()),
                new(ClaimTypes.Name, nd.HoTen),
                new(ClaimTypes.Role, nd.VaiTro.ToString()),
            };
            if (nd.HocSinhId is { } hs) claims.Add(new("hoc_sinh_id", hs.ToString()));
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return Results.Ok(nd);
        });

        g.MapPost("/dang-xuat", async (HttpContext http) =>
        {
            await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Ok(new { thanhCong = true });
        });

        g.MapGet("/toi", (ClaimsPrincipal u) => Results.Ok(u.NguoiDung())).RequireAuthorization();

        app.MapGet("/api/nhat-ky", async (NhatKyService sv) => Results.Ok(await sv.DanhSachAsync()))
           .RequireAuthorization(ApiChung.ChiQuanTri);
    }
}
