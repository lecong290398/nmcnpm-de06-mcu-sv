using System.Text.Json.Serialization;
using McuSv.Api.Endpoints;
using McuSv.Application;
using McuSv.Domain;
using McuSv.Infrastructure;
using McuSv.Infrastructure.DuLieu;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- Dịch vụ ----
builder.Services.AddUngDung();
builder.Services.AddHaTang(builder.Configuration.GetConnectionString("McuSv")!);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Xác thực bằng cookie: HttpOnly (JavaScript không đọc được), SameSite=Strict (chống gửi yêu cầu giả mạo từ trang khác)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "mcusv.auth";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Strict;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.SlidingExpiration = true;
        // API trả 401/403 thay vì chuyển hướng sang trang đăng nhập
        o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
        o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(ApiChung.ChiQuanTri, p => p.RequireRole(nameof(VaiTro.QuanTri)))
    .AddPolicy(ApiChung.NhanVien, p => p.RequireRole(nameof(VaiTro.QuanTri), nameof(VaiTro.GiaoVien)));

var app = builder.Build();

// ---- Tạo/cập nhật CSDL và nạp dữ liệu mẫu khi khởi động ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SvDbContext>();
    await db.Database.MigrateAsync();
    await DuLieuMau.NapAsync(db);
}

// ---- Pipeline ----
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapXacThuc();
app.MapHocSinhLop();
app.MapGhiDanh();
app.MapDiemDanh();

// Trang web (Vue) đã build nằm trong wwwroot; mọi đường dẫn không phải /api trả về index.html
app.MapFallback("/api/{**duongDan}", () => Results.NotFound(new { loi = "Không tìm thấy chức năng." }));
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
