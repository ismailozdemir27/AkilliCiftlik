using AkilliCiftlik.Business.Degerleme;
using AkilliCiftlik.DataAccess.Concrete;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Raporlama;

public record SayiOgesi(string Etiket, decimal Deger);

/// <summary>Bir hayvanın son 7 gündeki günlük süt ortalaması ile ondan önceki 7 günün karşılaştırması.</summary>
public record SutVerimiDegisimi(string HayvanAdi, string Tur, decimal Onceki, decimal Son)
{
    /// <summary>Günlük doğal oynamalar düşüş sayılmasın diye sınır %10'dur.</summary>
    public const decimal DususSiniri = 10;

    public decimal DegisimYuzdesi => Onceki == 0 ? 0 : (Son - Onceki) / Onceki * 100;
    public bool DustuMu => DegisimYuzdesi < -DususSiniri;
}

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

    /// <summary>İki haftada da süt kaydı olan mevcut hayvanlar; en çok düşen başta.</summary>
    public List<SutVerimiDegisimi> SutVerimiDegisimleri()
    {
        var son = SonSutTarihi() ?? DateTime.Today;
        var haftaBasi = son.AddDays(-7);
        var oncekiHaftaBasi = son.AddDays(-14);
        var hayvanlar = MevcutHayvanlar().ToDictionary(h => h.Id);
        return _sut.Listele(s => s.Tarih > oncekiHaftaBasi && s.Tarih <= son)
            .Where(s => hayvanlar.ContainsKey(s.HayvanId))
            .GroupBy(s => s.HayvanId)
            .Where(g => g.Any(s => s.Tarih > haftaBasi) && g.Any(s => s.Tarih <= haftaBasi))
            .Select(g => new SutVerimiDegisimi(hayvanlar[g.Key].Ad ?? hayvanlar[g.Key].KupeNo, hayvanlar[g.Key].Irk?.Tur?.Ad ?? "",
                g.Where(s => s.Tarih <= haftaBasi).Average(s => s.MiktarLitre),
                g.Where(s => s.Tarih > haftaBasi).Average(s => s.MiktarLitre)))
            .OrderBy(d => d.DegisimYuzdesi)
            .ToList();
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
        var kontroller = YaklasanKontroller();
        var satislar = _satislar.Listele();

        // Toplamlar burada hesaplanır; küçük dil modelleri uzun listeleri doğru sayamaz.
        sb.AppendLine($"Bugün: {DateTime.Today:dd.MM.yyyy}");
        sb.AppendLine("GENEL DURUM:");
        sb.AppendLine($"- Mevcut hayvan sayısı: {hayvanlar.Count} ({string.Join(", ", TureGoreHayvanSayisi().Select(t => $"{t.Deger:0} {t.Etiket.ToLower()}"))})");
        sb.AppendLine($"- {son:dd.MM.yyyy} günü toplam süt: {sutKayitlari.Where(s => s.Tarih == son).Sum(s => s.MiktarLitre):0.0} litre");
        sb.AppendLine($"- Aktif pazar ilanı: {AktifIlanSayisi()}");
        sb.AppendLine($"- Yapılan satış: {satislar.Count} adet, toplam {satislar.Sum(s => s.SatisFiyati):0} TL");

        var geciken = kontroller.Where(k => k.SonrakiKontrolTarihi < DateTime.Today).ToList();
        KontrolleriYaz(sb, $"TARİHİ GEÇMİŞ SAĞLIK KONTROLLERİ ({geciken.Count} adet):", geciken);
        var yaklasan = kontroller.Except(geciken).ToList();
        KontrolleriYaz(sb, $"ÖNÜMÜZDEKİ 30 GÜNDEKİ SAĞLIK KONTROLLERİ ({yaklasan.Count} adet):", yaklasan);

        SutVerimleriniYaz(sb, SutVerimiDegisimleri());

        sb.AppendLine("SATIŞA ÇIKARMAYA EN UYGUN ADAYLAR (ilanda olmayan, 24 aydan büyük erkekler; en değerliden başlayarak):");
        foreach (var h in hayvanlar.Where(h => h.Durum == HayvanDurumu.Aktif && h.Cinsiyet == Cinsiyet.Erkek && h.YasAy >= 24)
                     .OrderByDescending(DegerHesaplayiciFabrikasi.TahminiDeger).Take(3))
            sb.AppendLine($"- {h.Ad}: {h.Irk?.Ad} {h.Irk?.Tur?.Ad.ToLower()}, {h.Agirlik:0} kg, tahmini değer {DegerHesaplayiciFabrikasi.TahminiDeger(h):0} TL");

        sb.AppendLine("AKTİF İLANLAR:");
        foreach (var i in _ilanlar.Listele(i => i.Durum == IlanDurumu.Aktif, i => i.Hayvan))
            sb.AppendLine($"- {i.Hayvan?.Ad}: {i.Baslik}, {i.Fiyat:0} TL");

        sb.AppendLine("TÜM HAYVANLAR (ad, cinsiyet, yaş ay, kg):");
        foreach (var grup in hayvanlar.GroupBy(h => h.Irk?.Tur?.Ad))
            sb.AppendLine($"- {grup.Key}: " + string.Join("; ", grup.Select(h => $"{h.Ad} {h.Cinsiyet.Aciklama()} {h.YasAy} {h.Agirlik:0.#}")));
        return sb.ToString();
    }

    // Her satırda önceki ve yeni değer birlikte verilir; model eksik değeri tahmin etmek zorunda kalmaz.
    private static void SutVerimleriniYaz(System.Text.StringBuilder sb, List<SutVerimiDegisimi> degisimler)
    {
        var dusenler = degisimler.Where(d => d.DustuMu).ToList();
        sb.AppendLine($"SÜT VERİMİ DÜŞEN HAYVANLAR (tam liste, {dusenler.Count} adet):");
        if (dusenler.Count == 0) sb.AppendLine("- yok");
        foreach (var d in dusenler)
            sb.AppendLine($"- {d.HayvanAdi} ({d.Tur}): günde {d.Onceki:0.0} litreden {d.Son:0.0} litreye düştü (%{-d.DegisimYuzdesi:0} azalma)");
        sb.AppendLine("Bu listede olmayan hiçbir hayvanın süt verimi düşmedi. 'Başka var mı?' diye sorulursa cevap: Hayır, başka yok.");

        sb.AppendLine("SÜT VERİMİ DÜŞMEYEN HAYVANLAR (önceki hafta -> bu hafta, günlük ortalama litre):");
        foreach (var d in degisimler.Where(d => !d.DustuMu))
            sb.AppendLine($"- {d.HayvanAdi} ({d.Tur}): {d.Onceki:0.0} -> {d.Son:0.0} (normal)");
    }

    private static void KontrolleriYaz(System.Text.StringBuilder sb, string baslik, List<SaglikKaydi> kontroller)
    {
        sb.AppendLine(baslik);
        if (kontroller.Count == 0) sb.AppendLine("- yok");
        foreach (var k in kontroller)
            sb.AppendLine($"- {k.Hayvan?.Ad}: {k.SonrakiKontrolTarihi:dd.MM.yyyy} ({k.Aciklama})");
    }
}
