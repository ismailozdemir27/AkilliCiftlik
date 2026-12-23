using AkilliCiftlik.Business.Degerleme;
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

        var dusenler = new List<string>();
        var normaller = new List<string>();
        foreach (var grup in sutKayitlari.GroupBy(s => s.HayvanId))
        {
            if (hayvanlar.FirstOrDefault(h => h.Id == grup.Key) is not { } h) continue;
            var yeni = grup.Where(s => s.Tarih > son.AddDays(-7)).Select(s => s.MiktarLitre).ToList();
            var eski = grup.Where(s => s.Tarih > son.AddDays(-14) && s.Tarih <= son.AddDays(-7)).Select(s => s.MiktarLitre).ToList();
            if (yeni.Count == 0) continue;
            if (eski.Count > 0 && yeni.Average() < eski.Average() * 0.9m)
                dusenler.Add($"- {h.Ad}: günde {eski.Average():0.0} litreden {yeni.Average():0.0} litreye düştü");
            else
                normaller.Add($"{h.Ad} {yeni.Average():0.0}");
        }
        sb.AppendLine($"SON 7 GÜNDE SÜT VERİMİ DÜŞEN HAYVANLAR ({dusenler.Count} adet):");
        sb.AppendLine(dusenler.Count == 0 ? "- yok" : string.Join("\n", dusenler));
        sb.AppendLine($"Süt verimi normal olanlar (günlük ortalama litre): {string.Join(", ", normaller)}");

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

    private static void KontrolleriYaz(System.Text.StringBuilder sb, string baslik, List<SaglikKaydi> kontroller)
    {
        sb.AppendLine(baslik);
        if (kontroller.Count == 0) sb.AppendLine("- yok");
        foreach (var k in kontroller)
            sb.AppendLine($"- {k.Hayvan?.Ad}: {k.SonrakiKontrolTarihi:dd.MM.yyyy} ({k.Aciklama})");
    }
}
