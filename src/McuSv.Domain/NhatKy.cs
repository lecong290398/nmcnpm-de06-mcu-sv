namespace McuSv.Domain;

/// <summary>Nhật ký thao tác: ai làm gì, lúc nào.</summary>
public class NhatKy
{
    public long Id { get; set; }
    public DateTime ThoiGian { get; set; }
    public int? NguoiDungId { get; set; }
    public string TenNguoiDung { get; set; } = "";
    public string HanhDong { get; set; } = "";
    public string DoiTuong { get; set; } = "";
    public string MoTa { get; set; } = "";
}
