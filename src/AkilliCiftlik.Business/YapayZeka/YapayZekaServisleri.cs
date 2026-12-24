using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.DataAccess;

namespace AkilliCiftlik.Business.YapayZeka;

/// <summary>
/// HTTP üzerinden çalışan yapay zeka servislerinin ortak atası.
/// İstek gönderme, zaman aşımı ve hata yönetimi burada; istek/yanıt biçimi alt sınıflarda.
/// </summary>
public abstract class HttpYapayZekaServisi : IYapayZekaServisi
{
    // HttpClient tek örnek olarak paylaşılır (her istekte yeni oluşturmak soket tüketir).
    protected static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(180) }; // yerel model yavaş olabilir

    protected string Model { get; }

    protected HttpYapayZekaServisi(string model) => Model = model;

    public abstract string SaglayiciAdi { get; }

    protected abstract HttpRequestMessage IstekOlustur(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar);

    protected abstract string YanitiCoz(JsonNode yanit);

    public async Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default)
    {
        HttpResponseMessage cevap;
        try
        {
            cevap = await GonderAsync(() => IstekOlustur(sistemTalimati, mesajlar), iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new IsKuraliException($"{SaglayiciAdi} servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.\n({ex.Message})");
        }
        catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new IsKuraliException($"{SaglayiciAdi} zamanında yanıt vermedi. Lütfen tekrar deneyin.");
        }

        using (cevap)
        {
            var govde = await cevap.Content.ReadAsStringAsync(iptal);
            if (!cevap.IsSuccessStatusCode)
                throw new IsKuraliException($"{SaglayiciAdi} hata döndürdü ({(int)cevap.StatusCode}): {HataMesajiniAyikla(govde)}");

            var json = JsonNode.Parse(govde) ?? throw new IsKuraliException("Yapay zeka boş yanıt döndürdü.");
            var metin = YanitiCoz(json);
            return string.IsNullOrWhiteSpace(metin) ? "(Yapay zeka bir yanıt üretmedi.)" : metin.Trim();
        }
    }

    /// <summary>Anlık bağlantı kopması veya sunucu yoğunluğunda (503) isteği kısa aralıklarla yeniden dener.</summary>
    private static async Task<HttpResponseMessage> GonderAsync(Func<HttpRequestMessage> istekOlustur, CancellationToken iptal)
    {
        const int enFazlaDeneme = 3;
        for (var deneme = 1; ; deneme++)
        {
            using var istek = istekOlustur(); // aynı istek nesnesi ikinci kez gönderilemez
            try
            {
                var cevap = await Http.SendAsync(istek, iptal);
                if (cevap.StatusCode != System.Net.HttpStatusCode.ServiceUnavailable || deneme == enFazlaDeneme) return cevap;
                cevap.Dispose();
            }
            catch (HttpRequestException) when (deneme < enFazlaDeneme) { }
            await Task.Delay(TimeSpan.FromSeconds(deneme), iptal);
        }
    }

    private static string HataMesajiniAyikla(string govde)
    {
        try { return JsonNode.Parse(govde)?["error"]?["message"]?.GetValue<string>() ?? govde; }
        catch (JsonException) { return govde.Length > 300 ? govde[..300] : govde; }
    }
}

/// <summary>Google Gemini REST API (ücretsiz anahtar: aistudio.google.com).</summary>
public class GeminiServisi : HttpYapayZekaServisi
{
    private readonly string _apiAnahtari;

    public GeminiServisi(string apiAnahtari, string model) : base(model) => _apiAnahtari = apiAnahtari;

    public override string SaglayiciAdi => $"Google Gemini ({Model})";

    protected override HttpRequestMessage IstekOlustur(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar)
    {
        var govde = new
        {
            system_instruction = new { parts = new[] { new { text = sistemTalimati } } },
            contents = mesajlar.Select(m => new
            {
                role = m.KullaniciMi ? "user" : "model",
                parts = new[] { new { text = m.Metin } }
            })
        };
        var istek = new HttpRequestMessage(HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent")
        {
            Content = JsonContent.Create(govde)
        };
        istek.Headers.Add("x-goog-api-key", _apiAnahtari);
        return istek;
    }

    protected override string YanitiCoz(JsonNode yanit)
    {
        var parcalar = yanit["candidates"]?[0]?["content"]?["parts"]?.AsArray();
        return parcalar is null ? "" : string.Concat(parcalar.Select(p => p?["text"]?.GetValue<string>()));
    }
}

/// <summary>Bilgisayarda çalışan yerel model (ollama.com). İnternet ve API anahtarı gerektirmez.</summary>
public class OllamaServisi : HttpYapayZekaServisi
{
    private readonly string _adres;

    public OllamaServisi(string adres, string model) : base(model) => _adres = adres.TrimEnd('/');

    public override string SaglayiciAdi => $"Ollama ({Model})";

    protected override HttpRequestMessage IstekOlustur(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar)
    {
        var tumMesajlar = new[] { new { role = "system", content = sistemTalimati } }
            .Concat(mesajlar.Select(m => new { role = m.KullaniciMi ? "user" : "assistant", content = m.Metin }));
        return new HttpRequestMessage(HttpMethod.Post, $"{_adres}/api/chat")
        {
            Content = JsonContent.Create(new { model = Model, messages = tumMesajlar, stream = false,
                // Yerel model yavaş çalıştığı için yanıt uzunluğu sınırlanır.
                options = new { temperature = 0.2, num_predict = 350, num_ctx = 6144 } })
        };
    }

    protected override string YanitiCoz(JsonNode yanit) => yanit["message"]?["content"]?.GetValue<string>() ?? "";
}

/// <summary>Ayar dosyasındaki "YapayZeka" bölümüne göre doğru servisi oluşturur (fabrika).</summary>
public static class YapayZekaFabrikasi
{
    public static IYapayZekaServisi Olustur()
    {
        var saglayici = UygulamaAyarlari.Oku("YapayZeka:Saglayici") ?? "Gemini";

        if (saglayici.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
            return new OllamaServisi(
                UygulamaAyarlari.Oku("YapayZeka:OllamaAdresi") ?? "http://localhost:11434",
                UygulamaAyarlari.Oku("YapayZeka:Model") ?? "llama3.2");

        var anahtar = UygulamaAyarlari.Oku("YapayZeka:ApiAnahtari");
        if (string.IsNullOrWhiteSpace(anahtar) || anahtar.StartsWith("BURAYA"))
            throw new IsKuraliException(
                "Yapay zeka API anahtarı girilmemiş.\n\n" +
                "1) aistudio.google.com/apikey adresinden ücretsiz bir Gemini anahtarı alın.\n" +
                "2) Uygulama klasöründeki appsettings.json dosyasında \"ApiAnahtari\" alanına yapıştırın.\n" +
                "3) Uygulamayı yeniden başlatın.");

        return new GeminiServisi(anahtar, UygulamaAyarlari.Oku("YapayZeka:Model") ?? "gemini-3.5-flash-lite");
    }
}
