using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>Günlük süt üretim kaydı (yapay zeka verim analizinde kullanılır).</summary>
public class SutKaydi : BaseEntity
{
    private decimal _miktarLitre;

    public int HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Today;

    public decimal MiktarLitre
    {
        get => _miktarLitre;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(MiktarLitre), "Süt miktarı negatif olamaz.");
            _miktarLitre = value;
        }
    }

    public override string GorunenAd => $"{Tarih:dd.MM.yyyy} - {MiktarLitre} L";
}
