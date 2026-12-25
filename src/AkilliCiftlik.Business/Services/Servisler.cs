using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.Validation;
using AkilliCiftlik.DataAccess.Concrete;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Services;

public class CiftlikServisi() : ServisBase<Ciftlik>(new CiftlikDogrulayici())
{
    protected override void SilmedenOnce(int id)
    {
        if (new EfRepository<Hayvan>().VarMi(h => h.CiftlikId == id))
            throw new IsKuraliException("Bu çiftliğe kayıtlı hayvanlar var. Önce hayvanları başka çiftliğe taşıyın veya silin.");
        if (new EfRepository<Gider>().VarMi(g => g.CiftlikId == id))
            throw new IsKuraliException("Bu çiftliğin gider kayıtları olduğu için silinemez.");
    }
}

public class TurServisi
{
    private readonly EfRepository<Tur> _turler = new();
    private readonly EfRepository<Irk> _irklar = new();

    public List<Tur> TurleriListele() => _turler.Listele();
    public List<Irk> IrklariListele() => _irklar.Listele(dahilEt: x => x.Tur);
}

public class HayvanServisi() : ServisBase<Hayvan>(new HayvanDogrulayici())
{
    public override List<Hayvan> Listele() => Repo.Listele(null, x => x.Irk!.Tur, x => x.Ciftlik);

    public override Hayvan? Getir(int id) => Repo.Getir(id, x => x.Irk!.Tur, x => x.Ciftlik);

    public List<Hayvan> AktifHayvanlar() =>
        Repo.Listele(x => x.Durum == HayvanDurumu.Aktif || x.Durum == HayvanDurumu.Satista, x => x.Irk!.Tur, x => x.Ciftlik);

    protected override void EklemedenOnce(Hayvan h) => KupeBenzersizMi(h);

    protected override void GuncellemedenOnce(Hayvan h) => KupeBenzersizMi(h);

    protected override void SilmedenOnce(int id)
    {
        if (new EfRepository<Ilan>().VarMi(i => i.HayvanId == id))
            throw new IsKuraliException("Bu hayvanın pazar ilanı var. Satış geçmişi korunmak için silinemez; durumunu 'Satıldı' veya 'Öldü' yapabilirsiniz.");
        if (new EfRepository<Gider>().VarMi(g => g.HayvanId == id))
            throw new IsKuraliException("Bu hayvana yazılmış gider kayıtları var. Önce onları silin.");
    }

    private void KupeBenzersizMi(Hayvan h)
    {
        if (Repo.VarMi(x => x.KupeNo == h.KupeNo && x.Id != h.Id))
            throw new IsKuraliException($"'{h.KupeNo}' küpe numaralı başka bir hayvan zaten kayıtlı.");
    }
}

public class SaglikKaydiServisi() : ServisBase<SaglikKaydi>(new SaglikKaydiDogrulayici())
{
    public override List<SaglikKaydi> Listele() => Repo.Listele(null, x => x.Hayvan);

    public List<SaglikKaydi> HayvaninKayitlari(int hayvanId) => Repo.Listele(x => x.HayvanId == hayvanId);
}

public class SutKaydiServisi() : ServisBase<SutKaydi>(new SutKaydiDogrulayici())
{
    public override List<SutKaydi> Listele() => Repo.Listele(null, x => x.Hayvan);

    public List<SutKaydi> HayvaninKayitlari(int hayvanId) =>
        Repo.Listele(x => x.HayvanId == hayvanId).OrderBy(x => x.Tarih).ToList();

    protected override void EklemedenOnce(SutKaydi s)
    {
        if (Repo.VarMi(x => x.HayvanId == s.HayvanId && x.Tarih == s.Tarih))
            throw new IsKuraliException("Bu hayvan için bu tarihte zaten süt kaydı var.");
    }
}

public class MusteriServisi() : ServisBase<Musteri>(new MusteriDogrulayici())
{
    protected override void SilmedenOnce(int id)
    {
        if (new EfRepository<Satis>().VarMi(s => s.MusteriId == id))
            throw new IsKuraliException("Bu müşterinin satış kaydı olduğu için silinemez.");
    }
}

public class GiderServisi() : ServisBase<Gider>(new GiderDogrulayici())
{
    public override List<Gider> Listele() => Repo.Listele(null, x => x.Ciftlik, x => x.Hayvan);

    protected override void EklemedenOnce(Gider g) => HayvanCiftligeAitMi(g);

    protected override void GuncellemedenOnce(Gider g) => HayvanCiftligeAitMi(g);

    private static void HayvanCiftligeAitMi(Gider g)
    {
        if (g.HayvanId is not { } hayvanId) return;
        var hayvan = new EfRepository<Hayvan>().Getir(hayvanId) ?? throw new IsKuraliException("Hayvan bulunamadı.");
        if (hayvan.CiftlikId != g.CiftlikId)
            throw new IsKuraliException("Seçilen hayvan bu çiftliğe kayıtlı değil.");
    }
}

public class IlanServisi() : ServisBase<Ilan>(new IlanDogrulayici())
{
    public override List<Ilan> Listele() => Repo.Listele(null, x => x.Hayvan!.Irk!.Tur, x => x.Hayvan!.Ciftlik);

    public override Ilan? Getir(int id) => Repo.Getir(id, x => x.Hayvan!.Irk!.Tur);

    public List<Ilan> AktifIlanlar() => Repo.Listele(x => x.Durum == IlanDurumu.Aktif, x => x.Hayvan!.Irk!.Tur);

    /// <summary>İlan verilebilecek hayvanlar: aktif durumda olup başka aktif ilanı olmayanlar.</summary>
    public List<Hayvan> IlanVerilebilecekHayvanlar() =>
        new EfRepository<Hayvan>().Listele(h => h.Durum == HayvanDurumu.Aktif, h => h.Irk!.Tur);

    protected override void EklemedenOnce(Ilan ilan)
    {
        if (ilan.Durum != IlanDurumu.Aktif)
            throw new IsKuraliException("Yeni ilan yalnızca 'Aktif' durumda oluşturulabilir.");
        IlanVerilebilirMi(ilan);
    }

    private void IlanVerilebilirMi(Ilan ilan)
    {
        if (BaskaAktifIlanVarMi(ilan))
            throw new IsKuraliException("Bu hayvanın zaten aktif bir ilanı var.");
        var hayvan = new EfRepository<Hayvan>().Getir(ilan.HayvanId);
        if (hayvan is null || hayvan.Durum is HayvanDurumu.Satildi or HayvanDurumu.Oldu)
            throw new IsKuraliException("Satılmış veya ölmüş bir hayvan için ilan verilemez.");
    }

    private bool BaskaAktifIlanVarMi(Ilan ilan) =>
        Repo.VarMi(x => x.HayvanId == ilan.HayvanId && x.Id != ilan.Id && x.Durum == IlanDurumu.Aktif);

    protected override void EklendiktenSonra(Ilan ilan) => HayvanDurumunuDegistir(ilan.HayvanId, HayvanDurumu.Satista);

    protected override void GuncellemedenOnce(Ilan ilan)
    {
        var eski = Repo.Getir(ilan.Id) ?? throw new IsKuraliException("İlan bulunamadı.");
        if (eski.HayvanId != ilan.HayvanId)
            throw new IsKuraliException("Mevcut bir ilanın hayvanı değiştirilemez. Yeni ilan oluşturun.");
        if (eski.Durum == IlanDurumu.Satildi)
            throw new IsKuraliException("Satışı tamamlanmış ilan değiştirilemez.");
        if (ilan.Durum == IlanDurumu.Satildi)
            throw new IsKuraliException("İlan 'Satıldı' durumuna yalnızca Satış ekranından getirilebilir.");
        if (ilan.Durum == IlanDurumu.Aktif && eski.Durum != IlanDurumu.Aktif)
            IlanVerilebilirMi(ilan);
    }

    protected override void GuncellendiktenSonra(Ilan ilan)
    {
        if (ilan.Durum == IlanDurumu.Aktif)
        {
            HayvanDurumunuDegistir(ilan.HayvanId, HayvanDurumu.Satista);
            return;
        }
        // İptal edilen ilan, sonradan satılmış veya yeni ilana çıkmış hayvanın durumunu bozmamalı.
        var hayvan = new EfRepository<Hayvan>().Getir(ilan.HayvanId);
        if (hayvan?.Durum == HayvanDurumu.Satista && !BaskaAktifIlanVarMi(ilan))
            HayvanDurumunuDegistir(ilan.HayvanId, HayvanDurumu.Aktif);
    }

    protected override void SilmedenOnce(int id)
    {
        if (new EfRepository<Satis>().VarMi(s => s.IlanId == id))
            throw new IsKuraliException("Satışı gerçekleşmiş ilan silinemez.");
        var ilan = Repo.Getir(id);
        if (ilan is { Durum: IlanDurumu.Aktif })
            HayvanDurumunuDegistir(ilan.HayvanId, HayvanDurumu.Aktif);
    }

    internal static void HayvanDurumunuDegistir(int hayvanId, HayvanDurumu durum)
    {
        var repo = new EfRepository<Hayvan>();
        var hayvan = repo.Getir(hayvanId);
        if (hayvan is null || hayvan.Durum == durum) return;
        hayvan.Durum = durum;
        repo.Guncelle(hayvan);
    }
}

public class SatisServisi() : ServisBase<Satis>(new SatisDogrulayici())
{
    public override List<Satis> Listele() => Repo.Listele(null, x => x.Ilan!.Hayvan!.Irk, x => x.Musteri);

    /// <summary>Satış sözleşmesi için gereken tüm ilişkilerle birlikte getirir.</summary>
    public override Satis? Getir(int id) =>
        Repo.Getir(id, x => x.Musteri, x => x.Ilan!.Hayvan!.Irk!.Tur, x => x.Ilan!.Hayvan!.Ciftlik);

    protected override void EklemedenOnce(Satis s)
    {
        var ilan = new EfRepository<Ilan>().Getir(s.IlanId) ?? throw new IsKuraliException("İlan bulunamadı.");
        if (ilan.Durum != IlanDurumu.Aktif)
            throw new IsKuraliException("Yalnızca aktif ilanlar satılabilir.");
    }

    /// <summary>Satış kaydedilince ilan ve hayvan "Satıldı" durumuna geçer.</summary>
    protected override void EklendiktenSonra(Satis s)
    {
        var ilanRepo = new EfRepository<Ilan>();
        var ilan = ilanRepo.Getir(s.IlanId)!;
        ilan.Durum = IlanDurumu.Satildi;
        ilanRepo.Guncelle(ilan);
        IlanServisi.HayvanDurumunuDegistir(ilan.HayvanId, HayvanDurumu.Satildi);
    }

    protected override void GuncellemedenOnce(Satis s)
    {
        var eski = Repo.Getir(s.Id) ?? throw new IsKuraliException("Satış bulunamadı.");
        if (eski.IlanId != s.IlanId)
            throw new IsKuraliException("Satışın ilanı değiştirilemez.");
    }

    protected override void SilmedenOnce(int id) =>
        throw new IsKuraliException("Tamamlanmış satışlar silinemez (muhasebe kaydı).");
}
