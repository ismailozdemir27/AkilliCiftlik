using System.Net;
using System.Net.Sockets;
using System.Text;
using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.YapayZeka;

namespace AkilliCiftlik.Tests;

/// <summary>Gerçek yapay zeka servisi yerine bilgisayardaki küçük bir sahte sunucu kullanılır.</summary>
public class YapayZekaServisiTestleri
{
    [Theory]
    [InlineData(1, true)]   // bir kez yoğun, sonra cevap verir
    [InlineData(3, false)]  // üç denemede de yoğun
    public async Task YanitAl_SunucuYogunsaYenidenDener(int yogunlukSayisi, bool basarili)
    {
        var bosPort = new TcpListener(IPAddress.Loopback, 0);
        bosPort.Start();
        var adres = $"http://localhost:{((IPEndPoint)bosPort.LocalEndpoint).Port}";
        bosPort.Stop();
        using var sunucu = new HttpListener();
        sunucu.Prefixes.Add(adres + "/");
        sunucu.Start();
        var istekSayisi = 0;
        var beklenenIstek = basarili ? yogunlukSayisi + 1 : 3;
        var dinleyici = Task.Run(async () =>
        {
            while (istekSayisi < beklenenIstek)
            {
                var baglam = await sunucu.GetContextAsync();
                var yogun = ++istekSayisi <= yogunlukSayisi;
                baglam.Response.StatusCode = yogun ? 503 : 200;
                var govde = Encoding.UTF8.GetBytes(yogun ? "{\"error\":{\"message\":\"yoğun\"}}" : "{\"message\":{\"content\":\"tamam\"}}");
                await baglam.Response.OutputStream.WriteAsync(govde);
                baglam.Response.Close();
            }
        });

        var yanit = new OllamaServisi(adres, "test").YanitAlAsync("", new[] { new SohbetMesaji(true, "soru") });

        if (basarili) Assert.Equal("tamam", await yanit);
        else await Assert.ThrowsAsync<IsKuraliException>(() => yanit);
        await dinleyici;
        Assert.Equal(beklenenIstek, istekSayisi);
    }
}
