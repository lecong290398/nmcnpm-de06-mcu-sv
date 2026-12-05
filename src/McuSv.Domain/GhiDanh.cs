namespace McuSv.Domain;

public enum TrangThaiGhiDanh
{
    DangHoc = 1,
    DaNghi = 2,
    HoanThanh = 3
}

/// <summary>
/// Ghi danh: học sinh tham gia một lớp. Khi học sinh nghỉ, bản ghi được chuyển trạng thái chứ không bị xóa,
/// để giữ lịch sử. Một học sinh chỉ có tối đa một ghi danh "Đang học" trong cùng một lớp.
/// </summary>
public class GhiDanh
{
    public int Id { get; set; }
    public int HocSinhId { get; set; }
    public HocSinh? HocSinh { get; set; }
    public int LopHocId { get; set; }
    public LopHoc? LopHoc { get; set; }
    public DateOnly NgayGhiDanh { get; set; }
    public DateOnly? NgayKetThuc { get; set; }
    public TrangThaiGhiDanh TrangThai { get; set; } = TrangThaiGhiDanh.DangHoc;
}
