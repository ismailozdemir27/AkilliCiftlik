using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

public class SaglikKaydi : BaseEntity
{
    public int HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Today;
    public SaglikIslemTuru IslemTuru { get; set; }
    public string Aciklama { get; set; } = string.Empty;
    public string? Veteriner { get; set; }
    public decimal Maliyet { get; set; }
    public DateTime? SonrakiKontrolTarihi { get; set; }

    public override string GorunenAd => $"{Tarih:dd.MM.yyyy} {IslemTuru}";
}
