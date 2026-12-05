namespace McuSv.Application.Chung;

/// <summary>Lấy thời gian hiện tại qua giao diện để kiểm thử có thể giả lập ngày giờ.</summary>
public interface IDongHo
{
    DateTime BayGio { get; }
    DateOnly HomNay => DateOnly.FromDateTime(BayGio);
}

public class DongHoHeThong : IDongHo
{
    public DateTime BayGio => DateTime.Now;
}
