using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using McuSv.Domain;
using McuSv.Infrastructure.DuLieu;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Tests;

/// <summary>Đồng hồ giả: kiểm thử tự đặt ngày giờ hiện tại.</summary>
public class DongHoGia : IDongHo
{
    public DateTime BayGio { get; set; } = new(2026, 12, 16, 8, 0, 0);   // thứ Tư 16/12/2026
}

/// <summary>
/// CSDL thử nghiệm: SQLite chạy trong bộ nhớ, mỗi ca kiểm thử một CSDL mới, độc lập với SQL Server thật.
/// Dùng SQLite (có ràng buộc khóa ngoại, chỉ mục duy nhất) thay vì InMemory để kết quả gần với thực tế.
/// </summary>
public sealed class CsdlThu : IDisposable
{
    private readonly SqliteConnection _ketNoi;
    public SvDbContext Db { get; }
    public DongHoGia DongHo { get; } = new();
    public NhatKyService NhatKy { get; }

    public CsdlThu()
    {
        _ketNoi = new SqliteConnection("DataSource=:memory:");
        _ketNoi.Open();
        Db = new SvDbContext(new DbContextOptionsBuilder<SvDbContext>().UseSqlite(_ketNoi).Options);
        Db.Database.EnsureCreated();
        NhatKy = new NhatKyService(Db, DongHo);
    }

    public NguoiDung ThemNguoiDung(string ten, string matKhau, VaiTro vaiTro = VaiTro.QuanTri, string hoTen = "Người dùng thử")
    {
        var nd = new NguoiDung { TenDangNhap = ten, HoTen = hoTen, VaiTro = vaiTro, MatKhauHash = BamMatKhau.Bam(matKhau), NgayTao = DongHo.BayGio };
        Db.NguoiDungs.Add(nd);
        Db.SaveChanges();
        return nd;
    }

    public void Dispose()
    {
        Db.Dispose();
        _ketNoi.Dispose();
    }
}
