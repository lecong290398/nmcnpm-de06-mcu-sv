namespace McuSv.Domain;

public enum TrangThaiLop
{
    Nhap = 1,      // đang chuẩn bị, chưa nhận học sinh
    DangMo = 2,    // đang hoạt động, nhận ghi danh
    TamDung = 3,   // tạm nghỉ, không nhận ghi danh mới
    DaDong = 4     // đã kết thúc
}

/// <summary>Một lớp học cụ thể, do một giáo viên phụ trách.</summary>
public class LopHoc
{
    public int Id { get; set; }
    public string MaLop { get; set; } = "";
    public string TenLop { get; set; } = "";
    public int Khoi { get; set; }
    public int GiaoVienId { get; set; }
    public NguoiDung? GiaoVien { get; set; }
    public int SiSoToiDa { get; set; }
    public TrangThaiLop TrangThai { get; set; } = TrangThaiLop.Nhap;
    public DateTime NgayTao { get; set; }
    public List<LichHoc> LichHocs { get; set; } = [];
}

/// <summary>Một ca học trong tuần của lớp. Thu: 2 = Thứ Hai ... 7 = Thứ Bảy, 8 = Chủ nhật.</summary>
public class LichHoc
{
    public int Id { get; set; }
    public int LopHocId { get; set; }
    public int Thu { get; set; }
    public TimeOnly GioBatDau { get; set; }
    public TimeOnly GioKetThuc { get; set; }

    /// <summary>Đổi DayOfWeek của .NET sang cách đếm thứ của Việt Nam.</summary>
    public static int ThuCua(DateOnly ngay) => ngay.DayOfWeek == DayOfWeek.Sunday ? 8 : (int)ngay.DayOfWeek + 1;
}
