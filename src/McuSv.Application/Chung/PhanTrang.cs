namespace McuSv.Application.Chung;

/// <summary>Một trang dữ liệu kèm tổng số dòng để giao diện hiển thị phân trang.</summary>
public record PhanTrang<T>(List<T> DuLieu, int Trang, int SoDong, int TongSo)
{
    public int SoTrang => SoDong <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TongSo / (double)SoDong));
}
