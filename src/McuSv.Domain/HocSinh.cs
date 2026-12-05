namespace McuSv.Domain;

public enum TrangThaiHocSinh
{
    DangHoc = 1,
    BaoLuu = 2,
    NghiHoc = 3
}

/// <summary>Hồ sơ học sinh. Xóa là xóa mềm (DaXoa = true) để giữ lịch sử điểm danh.</summary>
public class HocSinh
{
    public int Id { get; set; }

    /// <summary>Mã học sinh tự sinh, dạng HS0001.</summary>
    public string MaHocSinh { get; set; } = "";
    public string HoTen { get; set; } = "";
    public DateOnly? NgaySinh { get; set; }
    public string GioiTinh { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string TenPhuHuynh { get; set; } = "";
    public string SdtPhuHuynh { get; set; } = "";
    public string TruongHoc { get; set; } = "";
    public int Khoi { get; set; }
    public TrangThaiHocSinh TrangThai { get; set; } = TrangThaiHocSinh.DangHoc;
    public bool DaXoa { get; set; }
    public DateTime NgayTao { get; set; }
}
