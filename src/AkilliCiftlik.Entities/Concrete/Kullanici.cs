using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Entities.Concrete;

/// <summary>Uygulamaya giriş yapan kişi. Şifrenin kendisi saklanmaz, yalnızca tuzlanmış özeti tutulur.</summary>
public class Kullanici : BaseEntity
{
    public string KullaniciAdi { get; set; } = string.Empty;
    public string AdSoyad { get; set; } = string.Empty;
    public string SifreOzeti { get; set; } = string.Empty;

    /// <summary>Şifre unutulunca kullanılan kodun özeti. Boşsa ilk girişte yeni kod üretilir.</summary>
    public string? KurtarmaOzeti { get; set; }

    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Calisan;
    public bool AktifMi { get; set; } = true;

    public override string GorunenAd => $"{AdSoyad} ({KullaniciAdi})";
}
