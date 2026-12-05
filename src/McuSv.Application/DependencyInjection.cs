using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using Microsoft.Extensions.DependencyInjection;

namespace McuSv.Application;

public static class DependencyInjection
{
    /// <summary>Đăng ký các service nghiệp vụ của tầng Application.</summary>
    public static IServiceCollection AddUngDung(this IServiceCollection services)
    {
        services.AddSingleton<IDongHo, DongHoHeThong>();
        services.AddScoped<NhatKyService>();
        services.AddScoped<XacThucService>();
        return services;
    }
}
