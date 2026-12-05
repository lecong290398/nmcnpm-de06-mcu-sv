using McuSv.Application.Chung;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Infrastructure.DuLieu;

public class SvDbContext(DbContextOptions<SvDbContext> options) : DbContext(options), ISvDb
{
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<NhatKy> NhatKys => Set<NhatKy>();
    public DbSet<HocSinh> HocSinhs => Set<HocSinh>();
    public DbSet<LopHoc> LopHocs => Set<LopHoc>();
    public DbSet<LichHoc> LichHocs => Set<LichHoc>();
    public DbSet<GhiDanh> GhiDanhs => Set<GhiDanh>();
    public DbSet<DiemDanh> DiemDanhs => Set<DiemDanh>();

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
            e.HasOne<HocSinh>().WithMany().HasForeignKey(x => x.HocSinhId).OnDelete(DeleteBehavior.Restrict);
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

        b.Entity<HocSinh>(e =>
        {
            e.ToTable("HocSinh");
            e.Property(x => x.MaHocSinh).HasMaxLength(10).IsRequired();
            e.HasIndex(x => x.MaHocSinh).IsUnique();
            e.Property(x => x.HoTen).HasMaxLength(100).IsRequired();
            e.Property(x => x.GioiTinh).HasMaxLength(5);
            e.Property(x => x.SoDienThoai).HasMaxLength(15);
            e.Property(x => x.TenPhuHuynh).HasMaxLength(100);
            e.Property(x => x.SdtPhuHuynh).HasMaxLength(15).IsRequired();
            e.Property(x => x.TruongHoc).HasMaxLength(150);
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.SdtPhuHuynh);
        });

        b.Entity<LopHoc>(e =>
        {
            e.ToTable("LopHoc");
            e.Property(x => x.MaLop).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.MaLop).IsUnique();
            e.Property(x => x.TenLop).HasMaxLength(100).IsRequired();
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.GiaoVien).WithMany().HasForeignKey(x => x.GiaoVienId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.LichHocs).WithOne().HasForeignKey(x => x.LopHocId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t => t.HasCheckConstraint("CK_LopHoc_SiSo", "[SiSoToiDa] BETWEEN 1 AND 100"));
        });

        b.Entity<LichHoc>(e =>
        {
            e.ToTable("LichHoc");
            e.HasIndex(x => new { x.LopHocId, x.Thu }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_LichHoc_Gio", "[GioBatDau] < [GioKetThuc]"));
        });

        b.Entity<GhiDanh>(e =>
        {
            e.ToTable("GhiDanh");
            e.Property(x => x.TrangThai).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.HocSinh).WithMany().HasForeignKey(x => x.HocSinhId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.LopHoc).WithMany().HasForeignKey(x => x.LopHocId).OnDelete(DeleteBehavior.Restrict);
            // Chốt chặn ở mức CSDL: một học sinh chỉ có một ghi danh "Đang học" trong một lớp
            e.HasIndex(x => new { x.HocSinhId, x.LopHocId }).IsUnique().HasFilter("[TrangThai] = 'DangHoc'")
             .HasDatabaseName("UX_GhiDanh_DangHoc");
            e.HasIndex(x => new { x.LopHocId, x.TrangThai });
        });

        b.Entity<DiemDanh>(e =>
        {
            e.ToTable("DiemDanh");
            e.Property(x => x.GhiChu).HasMaxLength(200);
            e.HasOne<LopHoc>().WithMany().HasForeignKey(x => x.LopHocId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.HocSinh).WithMany().HasForeignKey(x => x.HocSinhId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<NguoiDung>().WithMany().HasForeignKey(x => x.NguoiDiemDanhId).OnDelete(DeleteBehavior.Restrict);
            // Một học sinh chỉ có một kết quả cho mỗi buổi học
            e.HasIndex(x => new { x.LopHocId, x.Ngay, x.HocSinhId }).IsUnique();
            e.HasIndex(x => new { x.HocSinhId, x.Ngay });
        });
    }
}
