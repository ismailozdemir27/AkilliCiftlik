using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>Hayvan türü: Sığır, Koyun, Keçi, Tavuk...</summary>
public class Tur : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public HayvanKategorisi Kategori { get; set; }

    public List<Irk> Irklar { get; set; } = new();

    public override string GorunenAd => Ad;
}
