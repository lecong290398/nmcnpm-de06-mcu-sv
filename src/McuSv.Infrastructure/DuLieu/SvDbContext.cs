using McuSv.Application.Chung;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Infrastructure.DuLieu;

public class SvDbContext(DbContextOptions<SvDbContext> options) : DbContext(options), ISvDb
{
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<NhatKy> NhatKys => Set<NhatKy>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<NguoiDung>(e =>
        {
            e.ToTable("NguoiDung");
            e.Property(x => x.TenDangNhap).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.TenDangNhap).IsUnique();
            e.Property(x => x.HoTen).HasMaxLength(100).IsRequired();
            e.Property(x => x.MatKhauHash).HasMaxLength(200).IsRequired();
            e.Property(x => x.VaiTro).HasConversion<string>().HasMaxLength(20);
        });

        b.Entity<NhatKy>(e =>
        {
            e.ToTable("NhatKy");
            e.Property(x => x.TenNguoiDung).HasMaxLength(100);
            e.Property(x => x.HanhDong).HasMaxLength(50);
            e.Property(x => x.DoiTuong).HasMaxLength(50);
            e.Property(x => x.MoTa).HasMaxLength(500);
            e.HasIndex(x => x.ThoiGian);
        });
    }
}
