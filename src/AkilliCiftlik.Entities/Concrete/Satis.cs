using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

public class Satis : BaseEntity
{
    public int IlanId { get; set; }
    public Ilan? Ilan { get; set; }

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public DateTime SatisTarihi { get; set; } = DateTime.Today;
    public decimal SatisFiyati { get; set; }
    public OdemeTuru OdemeTuru { get; set; } = OdemeTuru.Nakit;

    public override string GorunenAd => $"{SatisTarihi:dd.MM.yyyy} - {SatisFiyati:N0} ₺";
}
