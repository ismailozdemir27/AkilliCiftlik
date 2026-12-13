using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.Entities.Concrete;

public class Ciftlik : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Il { get; set; } = string.Empty;
    public string? Ilce { get; set; }
    public string? Adres { get; set; }
    public string? Telefon { get; set; }

    public List<Hayvan> Hayvanlar { get; set; } = new();

    public override string GorunenAd => $"{Ad} ({Il})";
}
