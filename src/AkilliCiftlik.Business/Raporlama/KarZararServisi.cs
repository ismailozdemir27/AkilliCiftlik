using AkilliCiftlik.DataAccess;
using AkilliCiftlik.DataAccess.Concrete;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Raporlama;

/// <summary>Bir hayvanın seçilen dönemdeki geliri, kendisine yazılan gideri ve aradaki fark.</summary>
public record HayvanKarZarar(string KupeNo, string? Ad, string Tur, string Durum,
    decimal SutGeliri, decimal SatisGeliri, decimal SaglikGideri, decimal DigerGider)
{
    public decimal Net => SutGeliri + SatisGeliri - SaglikGideri - DigerGider;
}

/// <summary>Dönem özeti. Genel giderler (ör. toplu yem) hayvanlara dağıtılmaz, yalnızca toplama girer.</summary>
public record KarZararOzeti(List<HayvanKarZarar> Hayvanlar, decimal GenelGider)
{
    public decimal ToplamGelir => Hayvanlar.Sum(h => h.SutGeliri + h.SatisGeliri);
    public decimal ToplamGider => Hayvanlar.Sum(h => h.SaglikGideri + h.DigerGider) + GenelGider;
    public decimal NetKar => ToplamGelir - ToplamGider;
}

public record AylikKarZarar(string Ay, decimal Gelir, decimal Gider);

/// <summary>Süt, satış, sağlık ve gider kayıtlarını birleştirip kâr/zarar hesaplar.</summary>
public class KarZararServisi
{
    /// <summary>Litre fiyatı ayar dosyasında yoksa kullanılan örnek değer (₺).</summary>
    private const decimal VarsayilanSutFiyati = 20;

    private readonly EfRepository<Hayvan> _hayvanlar = new();
    private readonly EfRepository<SutKaydi> _sut = new();
    private readonly EfRepository<SaglikKaydi> _saglik = new();
    private readonly EfRepository<Satis> _satislar = new();
    private readonly EfRepository<Gider> _giderler = new();

    public static decimal AyarlardakiSutFiyati =>
        decimal.TryParse(UygulamaAyarlari.Oku("Ciftlik:SutLitreFiyati"), System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture, out var fiyat) && fiyat >= 0 ? fiyat : VarsayilanSutFiyati;

    public KarZararOzeti Hesapla(DateTime baslangic, DateTime bitis, decimal sutLitreFiyati)
    {
        var sut = _sut.Listele(s => s.Tarih >= baslangic && s.Tarih <= bitis).ToLookup(s => s.HayvanId);
        var saglik = _saglik.Listele(s => s.Tarih >= baslangic && s.Tarih <= bitis).ToLookup(s => s.HayvanId);
        var satis = _satislar.Listele(s => s.SatisTarihi >= baslangic && s.SatisTarihi <= bitis, s => s.Ilan)
            .ToLookup(s => s.Ilan!.HayvanId);
        var gider = _giderler.Listele(g => g.Tarih >= baslangic && g.Tarih <= bitis).ToLookup(g => g.HayvanId);

        var hayvanlar = _hayvanlar.Listele(null, h => h.Irk!.Tur)
            .Where(h => sut.Contains(h.Id) || saglik.Contains(h.Id) || satis.Contains(h.Id) || gider.Contains(h.Id))
            .Select(h => new HayvanKarZarar(h.KupeNo, h.Ad, h.Irk?.Tur?.Ad ?? "", h.Durum.Aciklama(),
                sut[h.Id].Sum(s => s.MiktarLitre) * sutLitreFiyati,
                satis[h.Id].Sum(s => s.SatisFiyati),
                saglik[h.Id].Sum(s => s.Maliyet),
                gider[h.Id].Sum(g => g.Tutar)))
            .OrderByDescending(h => h.Net)
            .ToList();
        return new KarZararOzeti(hayvanlar, gider[null].Sum(g => g.Tutar));
    }

    /// <summary>Son N ayın gelir ve gider toplamları (grafik için).</summary>
    public List<AylikKarZarar> Aylik(decimal sutLitreFiyati, int ay = 6)
    {
        var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return Enumerable.Range(0, ay)
            .Select(i => buAy.AddMonths(i - ay + 1))
            .Select(a => (Ay: a, Ozet: Hesapla(a, a.AddMonths(1).AddDays(-1), sutLitreFiyati)))
            .Select(x => new AylikKarZarar(x.Ay.ToString("MMM yy"), x.Ozet.ToplamGelir, x.Ozet.ToplamGider))
            .ToList();
    }
}
