using System.Security.Claims;
using System.Text;
using McuSv.Application.DiemDanhs;

namespace McuSv.Api.Endpoints;

public static class DiemDanhEndpoints
{
    public static void MapDiemDanh(this WebApplication app)
    {
        var g = app.MapGroup("/api/diem-danh").RequireAuthorization(ApiChung.NhanVien);

        // Danh sách học sinh của một buổi kèm kết quả đã điểm danh
        g.MapGet("/", async (int lopHocId, DateOnly ngay, DiemDanhService sv, ClaimsPrincipal u) =>
            (await sv.LayBuoiAsync(lopHocId, ngay, u.NguoiDung())).TraVe());

        // Lưu điểm danh cả lớp
        g.MapPost("/", async (LuuDiemDanhInput input, DiemDanhService sv, ClaimsPrincipal u) =>
            (await sv.LuuAsync(input, u.NguoiDung())).TraVe());

        // Báo cáo chuyên cần
        app.MapGet("/api/bao-cao/chuyen-can", async (int lopHocId, DateOnly tuNgay, DateOnly denNgay, DiemDanhService sv, ClaimsPrincipal u) =>
            (await sv.BaoCaoLopAsync(lopHocId, tuNgay, denNgay, u.NguoiDung())).TraVe())
           .RequireAuthorization(ApiChung.NhanVien);

        app.MapGet("/api/bao-cao/chuyen-can/xuat-excel", async (int lopHocId, DateOnly tuNgay, DateOnly denNgay, DiemDanhService sv, ClaimsPrincipal u) =>
        {
            var kq = await sv.BaoCaoLopAsync(lopHocId, tuNgay, denNgay, u.NguoiDung());
            if (!kq.ThanhCong) return Results.BadRequest(new { loi = kq.Loi });
            var bc = kq.DuLieu!;
            var sb = new StringBuilder();
            sb.AppendLine($"Báo cáo chuyên cần lớp {bc.MaLop} từ {bc.TuNgay:dd/MM/yyyy} đến {bc.DenNgay:dd/MM/yyyy}");
            sb.AppendLine("Mã HS,Họ tên,Số buổi,Có mặt,Vắng,Tỉ lệ có mặt (%)");
            foreach (var x in bc.HocSinhs)
                sb.AppendLine($"{x.MaHocSinh},\"{x.HoTen}\",{x.SoBuoi},{x.CoMat},{x.Vang},{x.TiLe.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            return Results.File([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(sb.ToString())],
                "text/csv; charset=utf-8", $"chuyen-can-{bc.MaLop}-{bc.TuNgay:yyyyMMdd}-{bc.DenNgay:yyyyMMdd}.csv");
        }).RequireAuthorization(ApiChung.NhanVien);

        // Học sinh xem lịch sử điểm danh của mình
        app.MapGet("/api/toi/diem-danh", async (DiemDanhService sv, ClaimsPrincipal u) =>
            u.NguoiDung().HocSinhId is { } hs ? Results.Ok(await sv.LichSuHocSinhAsync(hs)) : Results.Ok(Array.Empty<object>()))
           .RequireAuthorization();

        // Số liệu trang tổng quan
        app.MapGet("/api/tong-quan", async (TongQuanService sv, ClaimsPrincipal u) => Results.Ok(await sv.LayAsync(u.NguoiDung())))
           .RequireAuthorization(ApiChung.NhanVien);
    }
}
