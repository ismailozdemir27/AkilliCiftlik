using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>Canlı hayvan pazarındaki alıcı.</summary>
public class Musteri : BaseEntity
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string? Eposta { get; set; }
    public string? Il { get; set; }

    public List<Satis> Satislar { get; set; } = new();

    public override string GorunenAd => AdSoyad;
}
