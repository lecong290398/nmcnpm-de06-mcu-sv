using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Infrastructure.DuLieu;

/// <summary>Nạp dữ liệu mẫu (toàn bộ là dữ liệu giả) khi CSDL còn trống.</summary>
public static class DuLieuMau
{
    public static async Task NapAsync(SvDbContext db)
    {
        if (await db.NguoiDungs.AnyAsync()) return;

        var bayGio = DateTime.Now;
        db.NguoiDungs.AddRange(
            new NguoiDung { TenDangNhap = "quantri", HoTen = "Quản trị viên", VaiTro = VaiTro.QuanTri, MatKhauHash = BamMatKhau.Bam("QuanTri@123"), NgayTao = bayGio },
            new NguoiDung { TenDangNhap = "gv.an", HoTen = "Trần Văn An", VaiTro = VaiTro.GiaoVien, MatKhauHash = BamMatKhau.Bam("GiaoVien@123"), NgayTao = bayGio },
            new NguoiDung { TenDangNhap = "gv.binh", HoTen = "Lê Thị Bình", VaiTro = VaiTro.GiaoVien, MatKhauHash = BamMatKhau.Bam("GiaoVien@123"), NgayTao = bayGio });
        await db.SaveChangesAsync();
    }
}
