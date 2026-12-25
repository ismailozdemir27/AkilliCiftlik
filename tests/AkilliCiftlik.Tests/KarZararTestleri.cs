using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.Raporlama;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;

namespace AkilliCiftlik.Tests;

public class KarZararTestleri : VeritabaniTesti
{
    private static readonly DateTime Bugun = DateTime.Today;

    [Fact]
    public void Hesapla_GelirVeGideriHayvanaGoreAyirir()
    {
        var once = new KarZararServisi().Hesapla(Bugun, Bugun, 20);
        var hayvan = KayitliHayvan();
        new SutKaydiServisi().Kaydet(new SutKaydi { HayvanId = hayvan.Id, MiktarLitre = 10 });
        new SaglikKaydiServisi().Kaydet(new SaglikKaydi { HayvanId = hayvan.Id, Aciklama = "Aşı", Maliyet = 150 });
        new GiderServisi().Kaydet(new Gider { CiftlikId = hayvan.CiftlikId, HayvanId = hayvan.Id, Tutar = 500 });
        new GiderServisi().Kaydet(new Gider { CiftlikId = hayvan.CiftlikId, Tutar = 1000 });
        KayitliSatis(KayitliIlan(hayvan.Id).Id); // 95.000

        var ozet = new KarZararServisi().Hesapla(Bugun, Bugun, 20);

        var satir = ozet.Hayvanlar.Single(h => h.KupeNo == hayvan.KupeNo);
        Assert.Equal((200m, 95_000m, 150m, 500m), (satir.SutGeliri, satir.SatisGeliri, satir.SaglikGideri, satir.DigerGider));
        Assert.Equal(94_550m, satir.Net);
        Assert.Equal(1000m, ozet.GenelGider - once.GenelGider);
        Assert.Equal(93_550m, ozet.NetKar - once.NetKar);
    }

    [Fact]
    public void Hesapla_DonemDisindakiKayitlariSaymaz()
    {
        var hayvan = KayitliHayvan();
        new GiderServisi().Kaydet(new Gider { CiftlikId = hayvan.CiftlikId, HayvanId = hayvan.Id, Tutar = 500, Tarih = Bugun.AddDays(-1) });
        Assert.DoesNotContain(new KarZararServisi().Hesapla(Bugun, Bugun, 20).Hayvanlar, h => h.KupeNo == hayvan.KupeNo);
    }

    [Fact]
    public void Gider_BaskaCiftliginHayvaninaYazilamaz()
    {
        var hayvan = KayitliHayvan(); // 1 numaralı çiftlik
        Assert.Throws<IsKuraliException>(() => new GiderServisi().Kaydet(new Gider { CiftlikId = 2, HayvanId = hayvan.Id, Tutar = 100 }));
    }

    [Fact]
    public void Gider_SifirTutarReddedilir() =>
        Assert.Throws<DogrulamaException>(() => new GiderServisi().Kaydet(new Gider { CiftlikId = 1 }));

    [Fact]
    public void Hayvan_GideriVarsaSilinemez()
    {
        var hayvan = KayitliHayvan();
        new GiderServisi().Kaydet(new Gider { CiftlikId = hayvan.CiftlikId, HayvanId = hayvan.Id, Tutar = 100 });
        Assert.Throws<IsKuraliException>(() => new HayvanServisi().Sil(hayvan.Id));
    }
}
