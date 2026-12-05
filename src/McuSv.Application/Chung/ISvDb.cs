using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.Chung;

/// <summary>
/// Tầng Application chỉ biết tới giao diện này, không biết CSDL cụ thể là gì.
/// Tầng Infrastructure cài đặt nó bằng EF Core + SQL Server, còn kiểm thử dùng SQLite trong bộ nhớ.
/// </summary>
public interface ISvDb
{
    DbSet<NguoiDung> NguoiDungs { get; }
    DbSet<NhatKy> NhatKys { get; }
    DbSet<HocSinh> HocSinhs { get; }
    DbSet<LopHoc> LopHocs { get; }
    DbSet<LichHoc> LichHocs { get; }
    DbSet<GhiDanh> GhiDanhs { get; }
    DbSet<DiemDanh> DiemDanhs { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
