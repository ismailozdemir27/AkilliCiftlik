using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

public class Hayvan : BaseEntity
{
    private decimal _agirlik;

    /// <summary>Küpe numarası (benzersiz). Örn: TR340000012345</summary>
    public string KupeNo { get; set; } = string.Empty;
    public string? Ad { get; set; }
    public Cinsiyet Cinsiyet { get; set; } = Cinsiyet.Disi;
    public DateTime DogumTarihi { get; set; } = DateTime.Today;
    public HayvanDurumu Durum { get; set; } = HayvanDurumu.Aktif;
    public string? Notlar { get; set; }

    /// <summary>Kapsülleme: ağırlık negatif olamaz, setter içinde doğrulanır.</summary>
    public decimal Agirlik
    {
        get => _agirlik;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Agirlik), "Ağırlık negatif olamaz.");
            _agirlik = value;
        }
    }

    public int IrkId { get; set; }
    public Irk? Irk { get; set; }

    public int CiftlikId { get; set; }
    public Ciftlik? Ciftlik { get; set; }

    public List<SaglikKaydi> SaglikKayitlari { get; set; } = new();
    public List<SutKaydi> SutKayitlari { get; set; } = new();
    public List<Ilan> Ilanlar { get; set; } = new();

    /// <summary>Hesaplanan alan (veritabanına yazılmaz): ay cinsinden yaş.</summary>
    public int YasAy
    {
        get
        {
            var bugun = DateTime.Today;
            int ay = (bugun.Year - DogumTarihi.Year) * 12 + bugun.Month - DogumTarihi.Month;
            if (bugun.Day < DogumTarihi.Day) ay--;
            return Math.Max(ay, 0);
        }
    }

    public override string GorunenAd => string.IsNullOrWhiteSpace(Ad) ? KupeNo : $"{KupeNo} - {Ad}";
}
