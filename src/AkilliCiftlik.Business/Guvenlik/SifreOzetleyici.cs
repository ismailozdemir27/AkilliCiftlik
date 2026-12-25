using System.Security.Cryptography;

namespace AkilliCiftlik.Business.Guvenlik;

/// <summary>
/// Şifreleri PBKDF2 ile özetler. Her şifre için rastgele tuz üretilir; aynı şifreyi kullanan
/// iki kişinin özeti farklı olur. Biçim: tekrar.tuz.özet
/// </summary>
public static class SifreOzetleyici
{
    private const int Tekrar = 600_000, TuzBoyutu = 16, OzetBoyutu = 32;

    public static string Ozetle(string sifre)
    {
        var tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        var ozet = Hesapla(sifre, tuz, Tekrar);
        return $"{Tekrar}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(ozet)}";
    }

    public static bool Dogrula(string sifre, string kayitliOzet)
    {
        var parcalar = kayitliOzet.Split('.');
        if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out var tekrar)) return false;
        var beklenen = Convert.FromBase64String(parcalar[2]);
        // Sabit süreli karşılaştırma: süre farkından şifre tahmin edilemez.
        return CryptographicOperations.FixedTimeEquals(Hesapla(sifre, Convert.FromBase64String(parcalar[1]), tekrar), beklenen);
    }

    private static byte[] Hesapla(string sifre, byte[] tuz, int tekrar) =>
        Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, tekrar, HashAlgorithmName.SHA256, OzetBoyutu);
}
