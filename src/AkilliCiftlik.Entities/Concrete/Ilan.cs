using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>Canlı hayvan pazarında satışa çıkarılan hayvanın ilanı.</summary>
public class Ilan : BaseEntity
{
    private decimal _fiyat;

    public int HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public DateTime IlanTarihi { get; set; } = DateTime.Today;
    public IlanDurumu Durum { get; set; } = IlanDurumu.Aktif;

    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Fiyat), "Fiyat negatif olamaz.");
            _fiyat = value;
        }
    }

    public Satis? Satis { get; set; }

    public override string GorunenAd => Baslik;
}
