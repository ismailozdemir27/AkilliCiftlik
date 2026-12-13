namespace AkilliCiftlik.Entities.Abstract;

/// <summary>
/// Tüm varlıkların ortak atası (soyut sınıf + kalıtım).
/// Id ve zaman damgaları her tabloda ortak olduğu için burada toplanır.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GuncellemeTarihi { get; set; }

    /// <summary>Kaydın kullanıcıya gösterilecek kısa adı (çok biçimlilik: her alt sınıf kendine göre ezer).</summary>
    public abstract string GorunenAd { get; }

    public override string ToString() => GorunenAd;
}
