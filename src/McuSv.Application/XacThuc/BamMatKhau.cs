using System.Security.Cryptography;

namespace McuSv.Application.XacThuc;

/// <summary>
/// Băm mật khẩu bằng PBKDF2-SHA256 có muối ngẫu nhiên. Không bao giờ lưu mật khẩu gốc.
/// Chuỗi lưu trong CSDL có dạng: pbkdf2$&lt;số vòng&gt;$&lt;muối base64&gt;$&lt;băm base64&gt;
/// </summary>
public static class BamMatKhau
{
    private const int SoVong = 100_000;

    public static string Bam(string matKhau)
    {
        var muoi = RandomNumberGenerator.GetBytes(16);
        var bam = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi, SoVong, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2${SoVong}${Convert.ToBase64String(muoi)}${Convert.ToBase64String(bam)}";
    }

    public static bool KiemTra(string matKhau, string chuoiLuu)
    {
        var phan = chuoiLuu.Split('$');
        if (phan.Length != 4 || phan[0] != "pbkdf2" || !int.TryParse(phan[1], out var soVong))
            return false;
        var muoi = Convert.FromBase64String(phan[2]);
        var bamLuu = Convert.FromBase64String(phan[3]);
        var bam = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi, soVong, HashAlgorithmName.SHA256, bamLuu.Length);
        return CryptographicOperations.FixedTimeEquals(bam, bamLuu);
    }
}
