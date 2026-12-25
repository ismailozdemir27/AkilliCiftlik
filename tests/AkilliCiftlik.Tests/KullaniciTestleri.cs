using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Tests;

public class YetkiTestleri
{
    [Theory]
    [InlineData(KullaniciRolu.Yonetici, Modul.Kullanicilar, true, true)]
    [InlineData(KullaniciRolu.Veteriner, Modul.Saglik, true, true)]
    [InlineData(KullaniciRolu.Veteriner, Modul.Hayvanlar, true, false)]
    [InlineData(KullaniciRolu.Veteriner, Modul.Satislar, false, false)]
    [InlineData(KullaniciRolu.Calisan, Modul.Giderler, true, true)]
    [InlineData(KullaniciRolu.Calisan, Modul.KarZarar, false, false)]
    public void Rol_YalnizcaTanimliEkranlaraErisir(KullaniciRolu rol, Modul modul, bool gorur, bool degistirir)
    {
        Assert.Equal(gorur, Yetkiler.Gorebilir(rol, modul));
        Assert.Equal(degistirir, Yetkiler.Degistirebilir(rol, modul));
    }

    [Fact]
    public void Sifre_AyniSifreninOzetiHerSeferindeFarklidir()
    {
        var sifre = Guid.NewGuid().ToString();
        var ozet = SifreOzetleyici.Ozetle(sifre);
        Assert.NotEqual(ozet, SifreOzetleyici.Ozetle(sifre));
        Assert.DoesNotContain(sifre, ozet);
        Assert.True(SifreOzetleyici.Dogrula(sifre, ozet));
        Assert.False(SifreOzetleyici.Dogrula(sifre + "x", ozet));
    }
}

public class KullaniciServisiTestleri : VeritabaniTesti
{
    private readonly KullaniciServisi _servis = new();
    private readonly string _sifre = Guid.NewGuid().ToString();

    private Kullanici Ekle(string ad, KullaniciRolu rol)
    {
        var k = new Kullanici { KullaniciAdi = ad, AdSoyad = "Test Kişi", Rol = rol };
        _servis.Kaydet(k, _sifre);
        return k;
    }

    [Fact]
    public void GirisYap_DogruBilgilerleCalisirYanlisSifreyiReddeder()
    {
        Assert.True(_servis.HicKullaniciYok());
        var k = Ekle("Yonetici1", KullaniciRolu.Yonetici);

        Assert.Equal(k.Id, _servis.GirisYap(" yonetici1 ", _sifre).Id);
        Assert.Throws<IsKuraliException>(() => _servis.GirisYap("yonetici1", "yanlis-sifre"));
        Assert.Throws<IsKuraliException>(() => _servis.GirisYap("olmayan", _sifre));
    }

    [Fact]
    public void GirisYap_PasifKullaniciyiReddeder()
    {
        Ekle("yonetici", KullaniciRolu.Yonetici);
        var k = Ekle("calisan", KullaniciRolu.Calisan);
        k.AktifMi = false;
        _servis.Kaydet(k, null);
        Assert.Throws<IsKuraliException>(() => _servis.GirisYap("calisan", _sifre));
    }

    [Fact]
    public void Kaydet_SifreBosBirakilirsaEskiSifreGecerliKalir()
    {
        var k = Ekle("yonetici", KullaniciRolu.Yonetici);
        k.AdSoyad = "Yeni Ad";
        _servis.Kaydet(k, "");
        Assert.Equal("Yeni Ad", _servis.GirisYap("yonetici", _sifre).AdSoyad);
    }

    [Fact]
    public void Kaydet_KisaSifreVeAyniKullaniciAdiReddedilir()
    {
        Ekle("yonetici", KullaniciRolu.Yonetici);
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(new Kullanici { KullaniciAdi = "yeni", AdSoyad = "A" }, "kisa"));
        Assert.Throws<IsKuraliException>(() => Ekle("YONETICI", KullaniciRolu.Calisan));
    }

    [Fact]
    public void SonYonetici_SilinemezVeYetkisiAlinamaz()
    {
        var k = Ekle("yonetici", KullaniciRolu.Yonetici);
        Assert.Throws<IsKuraliException>(() => _servis.Sil(k.Id));
        k.Rol = KullaniciRolu.Calisan;
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(k, null));
    }

    [Fact]
    public void SifreSifirla_KurtarmaKoduBirKezKullanilir()
    {
        var k = Ekle("yonetici", KullaniciRolu.Yonetici);
        var kod = _servis.KurtarmaKoduOlustur(k.Id);
        var yeniSifre = Guid.NewGuid().ToString();

        Assert.Throws<IsKuraliException>(() => _servis.SifreSifirla("yonetici", "AAAA-AAAA-AAAA", yeniSifre));
        Assert.Throws<IsKuraliException>(() => _servis.SifreSifirla("yonetici", kod, "kisa"));
        _servis.SifreSifirla("yonetici", kod.ToLowerInvariant().Replace("-", " "), yeniSifre);

        Assert.Equal(k.Id, _servis.GirisYap("yonetici", yeniSifre).Id);
        Assert.Throws<IsKuraliException>(() => _servis.GirisYap("yonetici", _sifre));
        Assert.Throws<IsKuraliException>(() => _servis.SifreSifirla("yonetici", kod, _sifre));
    }

    [Fact]
    public void SifreSifirla_KoduOlmayanVePasifKullaniciReddedilir()
    {
        Ekle("yonetici", KullaniciRolu.Yonetici);
        var k = Ekle("calisan", KullaniciRolu.Calisan);
        Assert.Throws<IsKuraliException>(() => _servis.SifreSifirla("calisan", "", _sifre));

        var kod = _servis.KurtarmaKoduOlustur(k.Id);
        k.AktifMi = false;
        _servis.Kaydet(k, null);
        Assert.Throws<IsKuraliException>(() => _servis.SifreSifirla("calisan", kod, _sifre));
    }

    [Fact]
    public void Kaydet_KullaniciDuzenlenirseKurtarmaKoduKorunur()
    {
        var k = Ekle("yonetici", KullaniciRolu.Yonetici);
        var kod = _servis.KurtarmaKoduOlustur(k.Id);
        _servis.Kaydet(new Kullanici { Id = k.Id, KullaniciAdi = "yonetici", AdSoyad = "Yeni Ad", Rol = KullaniciRolu.Yonetici }, null);
        Assert.Equal("Yeni Ad", _servis.SifreSifirla("yonetici", kod, _sifre).AdSoyad);
    }

    [Fact]
    public void Listele_SifreOzetiniDisariVermez()
    {
        Ekle("yonetici", KullaniciRolu.Yonetici);
        Assert.All(_servis.Listele(), k => Assert.Empty(k.SifreOzeti));
    }
}
