using AkilliCiftlik.DataAccess.Concrete;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Raporlama;

public record SayiOgesi(string Etiket, decimal Deger);

/// <summary>Gösterge paneli ve yapay zeka asistanı için özet istatistikler üretir.</summary>
public class OzetServisi
{
    private readonly EfRepository<Hayvan> _hayvanlar = new();
    private readonly EfRepository<SutKaydi> _sut = new();
    private readonly EfRepository<SaglikKaydi> _saglik = new();
    private readonly EfRepository<Ilan> _ilanlar = new();
    private readonly EfRepository<Satis> _satislar = new();

    public List<Hayvan> MevcutHayvanlar() =>
        _hayvanlar.Listele(h => h.Durum == HayvanDurumu.Aktif || h.Durum == HayvanDurumu.Satista, h => h.Irk!.Tur, h => h.Ciftlik);

    public List<SayiOgesi> TureGoreHayvanSayisi() =>
        MevcutHayvanlar()
            .GroupBy(h => h.Irk?.Tur?.Ad ?? "Bilinmiyor")
            .Select(g => new SayiOgesi(g.Key, g.Count()))
            .OrderByDescending(x => x.Deger)
            .ToList();

    /// <summary>Son N günün günlük toplam süt üretimi (kaydı olmayan günler 0).</summary>
    public List<SayiOgesi> GunlukSutUretimi(int gun = 30)
    {
        var son = SonSutTarihi() ?? DateTime.Today;
        var baslangic = son.AddDays(-(gun - 1));
        var kayitlar = _sut.Listele(s => s.Tarih >= baslangic && s.Tarih <= son);
        return Enumerable.Range(0, gun)
            .Select(i => baslangic.AddDays(i))
            .Select(t => new SayiOgesi(t.ToString("dd.MM"), kayitlar.Where(k => k.Tarih == t).Sum(k => k.MiktarLitre)))
            .ToList();
    }

    public DateTime? SonSutTarihi()
    {
        var kayitlar = _sut.Listele();
        return kayitlar.Count == 0 ? null : kayitlar.Max(k => k.Tarih);
    }

    public List<SayiOgesi> AylikSatislar(int ay = 6)
    {
        var satislar = _satislar.Listele();
        var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return Enumerable.Range(0, ay)
            .Select(i => buAy.AddMonths(-(ay - 1) + i))
            .Select(a => new SayiOgesi(a.ToString("MMM yy"),
                satislar.Where(s => s.SatisTarihi.Year == a.Year && s.SatisTarihi.Month == a.Month).Sum(s => s.SatisFiyati)))
            .ToList();
    }

    public List<SaglikKaydi> YaklasanKontroller(int gun = 30)
    {
        var sinir = DateTime.Today.AddDays(gun);
        return _saglik.Listele(s => s.SonrakiKontrolTarihi != null && s.SonrakiKontrolTarihi <= sinir, s => s.Hayvan)
            .Where(s => s.Hayvan is { Durum: HayvanDurumu.Aktif or HayvanDurumu.Satista })
            .OrderBy(s => s.SonrakiKontrolTarihi)
            .ToList();
    }

    public int AktifIlanSayisi() => _ilanlar.Listele(i => i.Durum == IlanDurumu.Aktif).Count;

    public decimal ToplamSatisTutari() => _satislar.Listele().Sum(s => s.SatisFiyati);

    /// <summary>Yapay zeka asistanına bağlam olarak verilecek, çiftliğin metin halindeki özeti.</summary>
    public string MetinOzeti()
    {
        var sb = new System.Text.StringBuilder();
        var hayvanlar = MevcutHayvanlar();
        var sutKayitlari = _sut.Listele();
        var son = SonSutTarihi() ?? DateTime.Today;

        sb.AppendLine($"Bugün: {DateTime.Today:dd.MM.yyyy}");
        sb.AppendLine($"Mevcut hayvan sayısı: {hayvanlar.Count}");
        sb.AppendLine("HAYVANLAR (küpe | ad | tür/ırk | cinsiyet | yaş(ay) | kg | durum | çiftlik | son 7 gün süt ort. L):");
        foreach (var h in hayvanlar)
        {
            var sut = sutKayitlari.Where(s => s.HayvanId == h.Id && s.Tarih > son.AddDays(-7)).ToList();
            var sutMetni = sut.Count == 0 ? "-" : sut.Average(s => s.MiktarLitre).ToString("0.0");
            sb.AppendLine($"- {h.KupeNo} | {h.Ad} | {h.Irk?.Tur?.Ad}/{h.Irk?.Ad} | {h.Cinsiyet.Aciklama()} | {h.YasAy} | {h.Agirlik:0} | {h.Durum.Aciklama()} | {h.Ciftlik?.Ad} | {sutMetni}");
        }

        sb.AppendLine("YAKLAŞAN / GECİKEN SAĞLIK KONTROLLERİ:");
        foreach (var k in YaklasanKontroller(60))
            sb.AppendLine($"- {k.Hayvan?.KupeNo} {k.Hayvan?.Ad}: {k.SonrakiKontrolTarihi:dd.MM.yyyy} ({k.IslemTuru.Aciklama()} - {k.Aciklama})");

        sb.AppendLine("AKTİF İLANLAR:");
        foreach (var i in _ilanlar.Listele(i => i.Durum == IlanDurumu.Aktif, i => i.Hayvan))
            sb.AppendLine($"- {i.Baslik} | {i.Fiyat:0} TL | hayvan {i.Hayvan?.KupeNo}");

        sb.AppendLine($"Toplam satış tutarı: {ToplamSatisTutari():0} TL");
        return sb.ToString();
    }
}
