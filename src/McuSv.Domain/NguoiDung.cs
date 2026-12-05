namespace McuSv.Domain;

/// <summary>Tài khoản đăng nhập. Học sinh có thêm liên kết tới hồ sơ học sinh.</summary>
public class NguoiDung
{
    public int Id { get; set; }
    public string TenDangNhap { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string MatKhauHash { get; set; } = "";
    public VaiTro VaiTro { get; set; }

    /// <summary>Quản trị khóa tài khoản thì không đăng nhập được.</summary>
    public bool BiKhoa { get; set; }

    /// <summary>Số lần nhập sai mật khẩu liên tiếp.</summary>
    public int SoLanSai { get; set; }

    /// <summary>Tạm khóa sau nhiều lần nhập sai, tới thời điểm này.</summary>
    public DateTime? TamKhoaDen { get; set; }

    public int? HocSinhId { get; set; }
    public DateTime NgayTao { get; set; }
}
