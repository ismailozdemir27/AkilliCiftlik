using AkilliCiftlik.Business.Degerleme;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Tests;

/// <summary>Çok biçimlilik: aynı çağrı, hayvanın kategorisine göre farklı hesaplama yapar.</summary>
public class DegerHesaplayiciTestleri
{
    private static Hayvan Hayvan(HayvanKategorisi kategori, int yasAy, decimal agirlik, Cinsiyet cinsiyet = Cinsiyet.Disi) => new()
    {
        Agirlik = agirlik, Cinsiyet = cinsiyet, DogumTarihi = DateTime.Today.AddMonths(-yasAy),
        Irk = new Irk { Tur = new Tur { Kategori = kategori } }
    };

    [Theory]
    [InlineData(6, 35_200)]    // 100 kg x 320 x 1,10
    [InlineData(24, 32_000)]   // x 1,00
    [InlineData(60, 28_800)]   // x 0,90
    [InlineData(100, 24_000)]  // x 0,75
    public void Buyukbas_YasaGoreFiyatlanir(int yasAy, int beklenen) =>
        Assert.Equal(beklenen, DegerHesaplayiciFabrikasi.TahminiDeger(Hayvan(HayvanKategorisi.Buyukbas, yasAy, 100)));

    [Fact]
    public void Buyukbas_ErkekYuzdeBesDahaDegerli() =>
        Assert.Equal(33_600, DegerHesaplayiciFabrikasi.TahminiDeger(Hayvan(HayvanKategorisi.Buyukbas, 24, 100, Cinsiyet.Erkek)));

    [Theory]
    [InlineData(12, 16_500)]   // 50 kg x 300 x 1,10
    [InlineData(24, 15_000)]
    public void Kucukbas_YasaGoreFiyatlanir(int yasAy, int beklenen) =>
        Assert.Equal(beklenen, DegerHesaplayiciFabrikasi.TahminiDeger(Hayvan(HayvanKategorisi.Kucukbas, yasAy, 50)));

    [Theory]
    [InlineData(3, 250)]
    [InlineData(12, 400)]
    public void Kanatli_AgirligaBakilmadanAdetleFiyatlanir(int yasAy, int beklenen) =>
        Assert.Equal(beklenen, DegerHesaplayiciFabrikasi.TahminiDeger(Hayvan(HayvanKategorisi.Kanatli, yasAy, 99)));

    [Fact]
    public void TurBilgisiYoksaSifirDoner() => Assert.Equal(0, DegerHesaplayiciFabrikasi.TahminiDeger(new Hayvan()));
}
