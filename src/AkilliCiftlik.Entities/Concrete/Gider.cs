using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>
/// Çiftlik gideri. Hayvan seçilirse o hayvana, seçilmezse çiftliğin geneline yazılır.
/// Veteriner masrafları burada değil, sağlık kaydının maliyetinde tutulur (iki kez sayılmasın diye).
/// </summary>
public class Gider : BaseEntity
{
    private decimal _tutar;

    public int CiftlikId { get; set; }
    public Ciftlik? Ciftlik { get; set; }

    public int? HayvanId { get; set; }
    public Hayvan? Hayvan { get; set; }

    public GiderTuru Tur { get; set; } = GiderTuru.Yem;
    public DateTime Tarih { get; set; } = DateTime.Today;
    public string? Aciklama { get; set; }

    public decimal Tutar
    {
        get => _tutar;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Tutar), "Gider tutarı negatif olamaz.");
            _tutar = value;
        }
    }

    public override string GorunenAd => $"{Tarih:dd.MM.yyyy} {Tur.Aciklama()} - {Tutar:N0} ₺";
}
