using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.Validation;
using AkilliCiftlik.Entities.Concrete;

namespace AkilliCiftlik.Tests;

public class DogrulamaTestleri
{
    private static Hayvan GecerliHayvan() => new()
    {
        KupeNo = "TR270000000001", IrkId = 1, CiftlikId = 1, DogumTarihi = DateTime.Today.AddYears(-2), Agirlik = 400
    };

    [Fact]
    public void Hayvan_GecerliKayitHataVermez() => new HayvanDogrulayici().Dogrula(GecerliHayvan());

    [Theory]
    [InlineData("")]
    [InlineData("270000000001")]
    [InlineData("TR123")]
    [InlineData("TR27000000000A")]
    public void Hayvan_HataliKupeNumarasiReddedilir(string kupeNo)
    {
        var hayvan = GecerliHayvan();
        hayvan.KupeNo = kupeNo;
        Assert.Throws<DogrulamaException>(() => new HayvanDogrulayici().Dogrula(hayvan));
    }

    [Fact]
    public void Hayvan_BirdenFazlaHataBirAradaBildirilir()
    {
        var hayvan = new Hayvan { DogumTarihi = DateTime.Today.AddDays(1) };
        var hata = Assert.Throws<DogrulamaException>(() => new HayvanDogrulayici().Dogrula(hayvan));
        Assert.Equal(5, hata.Hatalar.Count); // küpe, ırk, çiftlik, doğum tarihi, ağırlık
    }

    [Theory]
    [InlineData(0)]
    [InlineData(81)]
    public void Sut_SinirDisiMiktarReddedilir(int litre) =>
        Assert.Throws<DogrulamaException>(() =>
            new SutKaydiDogrulayici().Dogrula(new SutKaydi { HayvanId = 1, MiktarLitre = litre }));

    [Theory]
    [InlineData("0532 000 00 00", "ali@ornek.com", true)]
    [InlineData("123", "ali@ornek.com", false)]
    [InlineData("0532 000 00 00", "ali@ornek", false)]
    public void Musteri_TelefonVeEpostaKontrolEdilir(string telefon, string eposta, bool gecerli)
    {
        var musteri = new Musteri { AdSoyad = "Ali Örnek", Telefon = telefon, Eposta = eposta };
        var hata = Record.Exception(() => new MusteriDogrulayici().Dogrula(musteri));
        Assert.Equal(gecerli, hata is null);
    }

    [Fact]
    public void Saglik_KontrolTarihiIslemdenOnceOlamaz() =>
        Assert.Throws<DogrulamaException>(() => new SaglikKaydiDogrulayici().Dogrula(new SaglikKaydi
        {
            HayvanId = 1, Aciklama = "Aşı", SonrakiKontrolTarihi = DateTime.Today.AddDays(-1)
        }));

    [Fact]
    public void Kapsulleme_NegatifDegerlerAtanamaz()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Hayvan { Agirlik = -1 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new Ilan { Fiyat = -1 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new SutKaydi { MiktarLitre = -1 });
    }
}
