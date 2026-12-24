using AkilliCiftlik.Business.Raporlama;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;

namespace AkilliCiftlik.Tests;

public class OzetServisiTestleri : VeritabaniTesti
{
    private readonly OzetServisi _servis = new();

    [Fact]
    public void SutVerimi_YalnizcaYuzdeOndanFazlaAzalanDusmusSayilir()
    {
        SutEkle("Düşen", onceki: 20, son: 15);
        SutEkle("Oynayan", onceki: 20, son: 19);
        SutEkle("Artan", onceki: 20, son: 24);

        var degisimler = _servis.SutVerimiDegisimleri();

        var dusen = degisimler.Single(d => d.HayvanAdi == "Düşen");
        Assert.True(dusen.DustuMu);
        Assert.Equal((20m, 15m, -25m), (dusen.Onceki, dusen.Son, dusen.DegisimYuzdesi));
        Assert.False(degisimler.Single(d => d.HayvanAdi == "Oynayan").DustuMu);
        Assert.False(degisimler.Single(d => d.HayvanAdi == "Artan").DustuMu);
    }

    [Fact]
    public void MetinOzeti_DusenVeNormalHayvaniOncekiVeYeniDegeriyleYazar()
    {
        SutEkle("Düşen", onceki: 20, son: 15);
        SutEkle("Oynayan", onceki: 20, son: 19);

        var metin = _servis.MetinOzeti();

        Assert.Contains($"- Düşen (Sığır): günde {20m:0.0} litreden {15m:0.0} litreye düştü (%25 azalma)", metin);
        Assert.Contains($"- Oynayan (Sığır): {20m:0.0} -> {19m:0.0} (normal)", metin);
    }

    // Kayıtlar bugün biter; örnek verilerden daha yeni oldukları için son hafta bu kayıtlara göre belirlenir.
    private void SutEkle(string ad, decimal onceki, decimal son)
    {
        var hayvan = YeniHayvan();
        hayvan.Ad = ad;
        new HayvanServisi().Kaydet(hayvan);
        var sut = new SutKaydiServisi();
        for (var gun = 0; gun < 14; gun++)
            sut.Kaydet(new SutKaydi { HayvanId = hayvan.Id, Tarih = DateTime.Today.AddDays(-gun), MiktarLitre = gun < 7 ? son : onceki });
    }
}
