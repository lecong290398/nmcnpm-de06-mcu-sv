namespace McuSv.Application.Chung;

/// <summary>Kết quả của một thao tác nghiệp vụ: thành công kèm dữ liệu, hoặc thất bại kèm thông báo lỗi.</summary>
public class KetQua
{
    public bool ThanhCong { get; init; }
    public string? Loi { get; init; }

    public static KetQua Ok() => new() { ThanhCong = true };
    public static KetQua That(string loi) => new() { ThanhCong = false, Loi = loi };
}

public class KetQua<T> : KetQua
{
    public T? DuLieu { get; init; }

    public static KetQua<T> Ok(T duLieu) => new() { ThanhCong = true, DuLieu = duLieu };
    public new static KetQua<T> That(string loi) => new() { ThanhCong = false, Loi = loi };
}
