using System.Security.Claims;
using McuSv.Application.HocSinhs;
using McuSv.Application.LopHocs;
using McuSv.Domain;

namespace McuSv.Api.Endpoints;

public record DoiTrangThaiLopRequest(TrangThaiLop TrangThai);

public static class HocSinhLopEndpoints
{
    public static void MapHocSinhLop(this WebApplication app)
    {
        // ---------------- Học sinh (chỉ Quản trị) ----------------
        var hs = app.MapGroup("/api/hoc-sinh").RequireAuthorization(ApiChung.ChiQuanTri);

        hs.MapGet("/", async (HocSinhService sv, string? tuKhoa, int? khoi, TrangThaiHocSinh? trangThai, int trang = 1, int soDong = 10) =>
            Results.Ok(await sv.DanhSachAsync(tuKhoa, khoi, trangThai, trang, soDong)));

        hs.MapGet("/{id:int}", async (int id, HocSinhService sv) =>
            await sv.ChiTietAsync(id) is { } x ? Results.Ok(x) : Results.NotFound(new { loi = "Không tìm thấy học sinh." }));

        hs.MapPost("/", async (HocSinhInput input, HocSinhService sv, ClaimsPrincipal u) =>
            (await sv.ThemAsync(input, u.NguoiDung())).TraVe());

        hs.MapPut("/{id:int}", async (int id, HocSinhInput input, HocSinhService sv, ClaimsPrincipal u) =>
            (await sv.SuaAsync(id, input, u.NguoiDung())).TraVe());

        hs.MapDelete("/{id:int}", async (int id, HocSinhService sv, ClaimsPrincipal u) =>
            (await sv.XoaAsync(id, u.NguoiDung())).TraVe());

        hs.MapGet("/xuat-excel", async (HocSinhService sv, string? tuKhoa, int? khoi, TrangThaiHocSinh? trangThai) =>
            Results.File(await sv.XuatCsvAsync(tuKhoa, khoi, trangThai), "text/csv; charset=utf-8",
                $"danh-sach-hoc-sinh-{DateTime.Now:yyyyMMdd}.csv"));

        // ---------------- Lớp học ----------------
        var lop = app.MapGroup("/api/lop-hoc").RequireAuthorization(ApiChung.NhanVien);

        lop.MapGet("/", async (LopHocService sv, ClaimsPrincipal u, TrangThaiLop? trangThai) =>
            Results.Ok(await sv.DanhSachAsync(u.NguoiDung(), trangThai)));

        lop.MapGet("/{id:int}", async (int id, LopHocService sv, ClaimsPrincipal u) =>
            await sv.ChiTietAsync(id, u.NguoiDung()) is { } x ? Results.Ok(x) : Results.NotFound(new { loi = "Không tìm thấy lớp học." }));

        lop.MapPost("/", async (LopHocInput input, LopHocService sv, ClaimsPrincipal u) =>
            (await sv.ThemAsync(input, u.NguoiDung())).TraVe()).RequireAuthorization(ApiChung.ChiQuanTri);

        lop.MapPut("/{id:int}", async (int id, LopHocInput input, LopHocService sv, ClaimsPrincipal u) =>
            (await sv.SuaAsync(id, input, u.NguoiDung())).TraVe()).RequireAuthorization(ApiChung.ChiQuanTri);

        lop.MapPut("/{id:int}/trang-thai", async (int id, DoiTrangThaiLopRequest req, LopHocService sv, ClaimsPrincipal u) =>
            (await sv.DoiTrangThaiAsync(id, req.TrangThai, u.NguoiDung())).TraVe()).RequireAuthorization(ApiChung.ChiQuanTri);

        lop.MapDelete("/{id:int}", async (int id, LopHocService sv, ClaimsPrincipal u) =>
            (await sv.XoaAsync(id, u.NguoiDung())).TraVe()).RequireAuthorization(ApiChung.ChiQuanTri);

        app.MapGet("/api/giao-vien", async (LopHocService sv) => Results.Ok(await sv.DanhSachGiaoVienAsync()))
           .RequireAuthorization(ApiChung.ChiQuanTri);
    }
}
