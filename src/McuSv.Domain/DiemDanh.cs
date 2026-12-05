namespace McuSv.Domain;

/// <summary>
/// Kết quả điểm danh của một học sinh trong một buổi học (lớp + ngày).
/// Mỗi học sinh chỉ có một bản ghi cho mỗi buổi; điểm danh lại thì cập nhật bản ghi cũ.
/// </summary>
public class DiemDanh
{
    public long Id { get; set; }
    public int LopHocId { get; set; }
    public int HocSinhId { get; set; }
    public HocSinh? HocSinh { get; set; }
    public DateOnly Ngay { get; set; }
    public bool CoMat { get; set; }
    public string GhiChu { get; set; } = "";
    public int NguoiDiemDanhId { get; set; }
    public DateTime ThoiGianCapNhat { get; set; }
}
