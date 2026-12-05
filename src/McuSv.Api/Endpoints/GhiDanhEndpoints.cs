using System.Security.Claims;
using McuSv.Application.GhiDanhs;
using McuSv.Domain;

namespace McuSv.Api.Endpoints;

public record KetThucGhiDanhRequest(TrangThaiGhiDanh TrangThai);

public static class GhiDanhEndpoints
{
    public static void MapGhiDanh(this WebApplication app)
    {
        // Danh sách học sinh của lớp: Quản trị, hoặc Giáo viên phụ trách lớp
        app.MapGet("/api/lop-hoc/{id:int}/hoc-sinh", async (int id, GhiDanhService sv, ClaimsPrincipal u, bool caDaNghi = false) =>
            await sv.DanhSachTheoLopAsync(id, u.NguoiDung(), caDaNghi) is { } ds ? Results.Ok(ds) : Results.NotFound(new { loi = "Không tìm thấy lớp học." }))
           .RequireAuthorization(ApiChung.NhanVien);

        app.MapGet("/api/lop-hoc/{id:int}/ung-vien", async (int id, GhiDanhService sv, string? tuKhoa) =>
            Results.Ok(await sv.UngVienAsync(id, tuKhoa)))
           .RequireAuthorization(ApiChung.ChiQuanTri);

        app.MapPost("/api/ghi-danh", async (GhiDanhInput input, GhiDanhService sv, ClaimsPrincipal u) =>
            (await sv.GhiDanhAsync(input, u.NguoiDung())).TraVe())
           .RequireAuthorization(ApiChung.ChiQuanTri);

        app.MapPut("/api/ghi-danh/{id:int}/ket-thuc", async (int id, KetThucGhiDanhRequest req, GhiDanhService sv, ClaimsPrincipal u) =>
            (await sv.KetThucAsync(id, req.TrangThai, u.NguoiDung())).TraVe())
           .RequireAuthorization(ApiChung.ChiQuanTri);

        // Học sinh xem các lớp mình đang học
        app.MapGet("/api/toi/lop-hoc", async (GhiDanhService sv, ClaimsPrincipal u) =>
            u.NguoiDung().HocSinhId is { } hs ? Results.Ok(await sv.LopCuaHocSinhAsync(hs)) : Results.Ok(Array.Empty<object>()))
           .RequireAuthorization();
    }
}
