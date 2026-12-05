using McuSv.Application.Chung;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.XacThuc;

/// <summary>Thông tin người dùng đang đăng nhập, lấy từ cookie.</summary>
public record NguoiDungHienTai(int Id, string HoTen, VaiTro VaiTro, int? HocSinhId);

public class XacThucService(ISvDb db, IDongHo dongHo, NhatKyService nhatKy)
{
    public const int SoLanSaiToiDa = 5;
    public static readonly TimeSpan ThoiGianTamKhoa = TimeSpan.FromMinutes(15);
    private const string LoiChung = "Sai tên đăng nhập hoặc mật khẩu.";

    /// <summary>
    /// Quy tắc đăng nhập:
    /// - Tên đăng nhập và mật khẩu không được để trống.
    /// - Tài khoản bị quản trị khóa thì không đăng nhập được.
    /// - Sai mật khẩu 5 lần liên tiếp thì tạm khóa 15 phút.
    /// - Đăng nhập đúng thì xóa bộ đếm sai.
    /// </summary>
    public async Task<KetQua<NguoiDungHienTai>> DangNhapAsync(string? tenDangNhap, string? matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            return KetQua<NguoiDungHienTai>.That("Vui lòng nhập tên đăng nhập và mật khẩu.");

        var ten = tenDangNhap.Trim().ToLowerInvariant();
        var nd = await db.NguoiDungs.FirstOrDefaultAsync(x => x.TenDangNhap == ten);
        if (nd is null)
            return KetQua<NguoiDungHienTai>.That(LoiChung);

        if (nd.BiKhoa)
            return KetQua<NguoiDungHienTai>.That("Tài khoản đã bị khóa. Vui lòng liên hệ quản trị.");

        var bayGio = dongHo.BayGio;
        if (nd.TamKhoaDen is { } den && den > bayGio)
            return KetQua<NguoiDungHienTai>.That($"Bạn nhập sai quá nhiều lần. Thử lại sau {den:HH:mm}.");

        if (!BamMatKhau.KiemTra(matKhau, nd.MatKhauHash))
        {
            nd.SoLanSai++;
            if (nd.SoLanSai >= SoLanSaiToiDa)
            {
                nd.TamKhoaDen = bayGio.Add(ThoiGianTamKhoa);
                nd.SoLanSai = 0;
                nhatKy.Ghi(nd, "Tạm khóa", "Tài khoản", $"Sai mật khẩu {SoLanSaiToiDa} lần liên tiếp");
            }
            await db.SaveChangesAsync();
            return KetQua<NguoiDungHienTai>.That(LoiChung);
        }

        nd.SoLanSai = 0;
        nd.TamKhoaDen = null;
        nhatKy.Ghi(nd, "Đăng nhập", "Tài khoản", "Đăng nhập thành công");
        await db.SaveChangesAsync();
        return KetQua<NguoiDungHienTai>.Ok(new NguoiDungHienTai(nd.Id, nd.HoTen, nd.VaiTro, nd.HocSinhId));
    }
}
