using McuSv.Application.Chung;
using McuSv.Infrastructure.DuLieu;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace McuSv.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Đăng ký CSDL SQL Server cho tầng hạ tầng.</summary>
    public static IServiceCollection AddHaTang(this IServiceCollection services, string chuoiKetNoi)
    {
        services.AddDbContext<SvDbContext>(o => o.UseSqlServer(chuoiKetNoi));
        services.AddScoped<ISvDb>(sp => sp.GetRequiredService<SvDbContext>());
        return services;
    }
}
