namespace AkilliCiftlik.Business.YapayZeka;

/// <summary>Sohbetteki tek bir mesaj.</summary>
public record SohbetMesaji(bool KullaniciMi, string Metin);

/// <summary>
/// Yapay zeka sağlayıcısından bağımsız arayüz. Uygulama yalnızca bu arayüzü bilir;
/// Gemini veya yerel Ollama modeli ayar dosyasından seçilir (çok biçimlilik).
/// </summary>
public interface IYapayZekaServisi
{
    string SaglayiciAdi { get; }

    Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default);
}
