using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>Türe bağlı ırk: Holstein, Simental, Merinos...</summary>
public class Irk : BaseEntity
{
    public string Ad { get; set; } = string.Empty;

    public int TurId { get; set; }
    public Tur? Tur { get; set; }

    public List<Hayvan> Hayvanlar { get; set; } = new();

    public override string GorunenAd => Tur is null ? Ad : $"{Tur.Ad} - {Ad}";
}
