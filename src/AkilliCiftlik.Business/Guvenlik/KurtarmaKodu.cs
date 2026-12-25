using System.Security.Cryptography;

namespace AkilliCiftlik.Business.Guvenlik;

/// <summary>Şifresini unutan kullanıcının yeni şifre belirlemesini sağlayan tek kullanımlık kod.</summary>
public static class KurtarmaKodu
{
    // Birbirine karışan 0/O ve 1/I harfleri kullanılmaz.
    private const string Karakterler = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <summary>XXXX-XXXX-XXXX biçiminde rastgele kod üretir.</summary>
    public static string Uret() =>
        string.Join('-', Enumerable.Range(0, 3).Select(_ => RandomNumberGenerator.GetString(Karakterler, 4)));

    /// <summary>Küçük harf, boşluk ve tire farklarını giderir; kullanıcı kodu tiresiz de yazabilir.</summary>
    public static string Sadelestir(string kod) =>
        new(kod.ToUpperInvariant().Select(c => c == 'İ' ? 'I' : c).Where(char.IsLetterOrDigit).ToArray());
}
