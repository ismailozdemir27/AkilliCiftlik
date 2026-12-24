using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Tests;

public class HayvanServisiTestleri : VeritabaniTesti
{
    private readonly HayvanServisi _servis = new();

    [Fact]
    public void Kaydet_YeniHayvaniEklerVeIliskileriGetirir()
    {
        var hayvan = KayitliHayvan();

        var okunan = _servis.Getir(hayvan.Id)!;
        Assert.Equal(hayvan.KupeNo, okunan.KupeNo);
        Assert.Equal("Sığır", okunan.Irk!.Tur!.Ad);
        Assert.NotNull(okunan.Ciftlik);
    }

    [Fact]
    public void Kaydet_MevcutHayvaniGunceller()
    {
        var hayvan = KayitliHayvan();
        hayvan.Agirlik = 555;
        _servis.Kaydet(hayvan);

        var okunan = _servis.Getir(hayvan.Id)!;
        Assert.Equal(555, okunan.Agirlik);
        Assert.NotNull(okunan.GuncellemeTarihi);
    }

    [Fact]
    public void Kaydet_AyniKupeNumarasiniReddeder()
    {
        var ilk = KayitliHayvan();
        var ikinci = YeniHayvan();
        ikinci.KupeNo = ilk.KupeNo;

        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(ikinci));
    }

    [Fact]
    public void Sil_IlaniOlmayanHayvaniSiler()
    {
        var hayvan = KayitliHayvan();
        _servis.Sil(hayvan.Id);
        Assert.Null(_servis.Getir(hayvan.Id));
    }

    [Fact]
    public void Sil_IlaniOlanHayvaniReddeder()
    {
        var hayvan = KayitliHayvan();
        KayitliIlan(hayvan.Id);
        Assert.Throws<IsKuraliException>(() => _servis.Sil(hayvan.Id));
    }
}

public class IlanServisiTestleri : VeritabaniTesti
{
    private readonly IlanServisi _servis = new();

    [Fact]
    public void Kaydet_IlanVerilenHayvaniSatistaYapar()
    {
        var hayvan = KayitliHayvan();
        KayitliIlan(hayvan.Id);
        Assert.Equal(HayvanDurumu.Satista, DurumuOku(hayvan.Id));
    }

    [Fact]
    public void Kaydet_AyniHayvanaIkinciAktifIlaniReddeder()
    {
        var hayvan = KayitliHayvan();
        KayitliIlan(hayvan.Id);
        Assert.Throws<IsKuraliException>(() => KayitliIlan(hayvan.Id));
    }

    [Fact]
    public void Kaydet_SatilmisHayvanaIlaniReddeder()
    {
        var hayvan = KayitliHayvan();
        KayitliSatis(KayitliIlan(hayvan.Id).Id);
        Assert.Throws<IsKuraliException>(() => KayitliIlan(hayvan.Id));
    }

    [Fact]
    public void Kaydet_IptalEdilenIlaninHayvaniTekrarAktifOlur()
    {
        var hayvan = KayitliHayvan();
        IptalEt(KayitliIlan(hayvan.Id));
        Assert.Equal(HayvanDurumu.Aktif, DurumuOku(hayvan.Id));
    }

    [Fact]
    public void Kaydet_IlanElleSatildiYapilamaz()
    {
        var ilan = KayitliIlan(KayitliHayvan().Id);
        ilan.Durum = IlanDurumu.Satildi;
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(ilan));
    }

    [Fact]
    public void Kaydet_EskiIptalIlanDuzenlenince_SatilmisHayvanSatildiKalir()
    {
        var hayvan = KayitliHayvan();
        var eski = KayitliIlan(hayvan.Id);
        IptalEt(eski);
        KayitliSatis(KayitliIlan(hayvan.Id).Id);

        eski.Aciklama = "Not eklendi";
        _servis.Kaydet(eski);

        Assert.Equal(HayvanDurumu.Satildi, DurumuOku(hayvan.Id));
    }

    [Fact]
    public void Kaydet_EskiIptalIlanDuzenlenince_YeniIlandakiHayvanSatistaKalir()
    {
        var hayvan = KayitliHayvan();
        var eski = KayitliIlan(hayvan.Id);
        IptalEt(eski);
        KayitliIlan(hayvan.Id);

        eski.Aciklama = "Not eklendi";
        _servis.Kaydet(eski);

        Assert.Equal(HayvanDurumu.Satista, DurumuOku(hayvan.Id));
    }

    [Fact]
    public void Kaydet_SatilmisHayvaninIptalIlaniTekrarAktifYapilamaz()
    {
        var hayvan = KayitliHayvan();
        var eski = KayitliIlan(hayvan.Id);
        IptalEt(eski);
        KayitliSatis(KayitliIlan(hayvan.Id).Id);

        eski.Durum = IlanDurumu.Aktif;
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(eski));
    }

    [Fact]
    public void Kaydet_BaskaAktifIlanVarkenIptalIlanTekrarAktifYapilamaz()
    {
        var hayvan = KayitliHayvan();
        var eski = KayitliIlan(hayvan.Id);
        IptalEt(eski);
        KayitliIlan(hayvan.Id);

        eski.Durum = IlanDurumu.Aktif;
        Assert.Throws<IsKuraliException>(() => _servis.Kaydet(eski));
    }

    private void IptalEt(Ilan ilan)
    {
        ilan.Durum = IlanDurumu.IptalEdildi;
        _servis.Kaydet(ilan);
    }
}

public class SatisServisiTestleri : VeritabaniTesti
{
    private readonly SatisServisi _servis = new();

    [Fact]
    public void Kaydet_IlaniVeHayvaniSatildiYapar()
    {
        var hayvan = KayitliHayvan();
        var ilan = KayitliIlan(hayvan.Id);
        var satis = KayitliSatis(ilan.Id);

        Assert.True(satis.Id > 0);
        Assert.Equal(IlanDurumu.Satildi, new IlanServisi().Getir(ilan.Id)!.Durum);
        Assert.Equal(HayvanDurumu.Satildi, DurumuOku(hayvan.Id));
    }

    [Fact]
    public void Kaydet_AyniIlanIkinciKezSatilamaz()
    {
        var ilan = KayitliIlan(KayitliHayvan().Id);
        KayitliSatis(ilan.Id);
        Assert.Throws<IsKuraliException>(() => KayitliSatis(ilan.Id));
    }

    [Fact]
    public void Sil_TamamlanmisSatisSilinemez()
    {
        var satis = KayitliSatis(KayitliIlan(KayitliHayvan().Id).Id);
        Assert.Throws<IsKuraliException>(() => _servis.Sil(satis.Id));
    }
}

public class DigerServisTestleri : VeritabaniTesti
{
    [Fact]
    public void SutKaydi_AyniGunIkinciKayitReddedilir()
    {
        var hayvan = KayitliHayvan();
        var servis = new SutKaydiServisi();
        servis.Kaydet(new SutKaydi { HayvanId = hayvan.Id, MiktarLitre = 20 });
        Assert.Throws<IsKuraliException>(() => servis.Kaydet(new SutKaydi { HayvanId = hayvan.Id, MiktarLitre = 21 }));
    }

    [Fact]
    public void Ciftlik_HayvaniVarsaSilinemez() =>
        Assert.Throws<IsKuraliException>(() => new CiftlikServisi().Sil(1));

    [Fact]
    public void Musteri_SatisiVarsaSilinemez()
    {
        KayitliSatis(KayitliIlan(KayitliHayvan().Id).Id);
        Assert.Throws<IsKuraliException>(() => new MusteriServisi().Sil(1));
    }
}
