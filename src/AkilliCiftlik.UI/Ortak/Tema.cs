using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>Uygulamanın renk, yazı tipi ve tema ayarları tek yerden yönetilir.</summary>
public static class Tema
{
    public static readonly Color MenuZemin = Color.FromArgb(27, 67, 50);
    public static readonly Color MenuUzeri = Color.FromArgb(38, 88, 66);
    public static readonly Color MenuSecili = Color.FromArgb(64, 145, 108);
    public static readonly Color MenuYazi = Color.FromArgb(226, 240, 232);
    public static readonly Color MenuBaslik = Color.FromArgb(149, 196, 170);

    public static readonly Color Yesil = Color.FromArgb(45, 125, 90);
    public static readonly Color Mavi = Color.FromArgb(37, 99, 175);
    public static readonly Color Turuncu = Color.FromArgb(217, 119, 6);
    public static readonly Color Kirmizi = Color.FromArgb(200, 55, 55);
    public static readonly Color Mor = Color.FromArgb(124, 77, 170);
    public static readonly Color Gri = Color.FromArgb(120, 128, 136);

    public static bool KoyuMu { get; private set; }

    /// <summary>Kart ve başlık çubuğu gibi yüzeylerin rengi.</summary>
    public static Color Yuzey => KoyuMu ? Color.FromArgb(43, 46, 50) : Color.White;
    public static Color Zemin => KoyuMu ? Color.FromArgb(32, 34, 37) : Color.FromArgb(243, 246, 244);
    public static Color Yazi => KoyuMu ? Color.FromArgb(235, 238, 240) : Color.FromArgb(33, 43, 38);
    public static Color SilikYazi => KoyuMu ? Color.FromArgb(165, 172, 178) : Color.FromArgb(105, 117, 111);
    public static Color Cizgi => KoyuMu ? Color.FromArgb(62, 66, 71) : Color.FromArgb(222, 229, 225);

    /// <summary>Program açılırken, ilk form oluşturulmadan önce çağrılır.</summary>
    public static void Baslat()
    {
        SkinManager.EnableFormSkins();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
        WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", 10f);
        Uygula(koyu: false);
    }

    public static void Uygula(bool koyu)
    {
        KoyuMu = koyu;
        if (koyu) UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, "Darkness");
        else UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
    }

    /// <summary>Ekrandaki ana işlem butonunu (Yeni, Kaydet, Gönder) öne çıkarır.</summary>
    public static void AnaButon(SimpleButton buton)
    {
        buton.Appearance.BackColor = Yesil;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
    }

    /// <summary>Durum metinlerinin rozet rengi.</summary>
    public static Color? RozetRengi(string metin) => metin switch
    {
        "Aktif" or "Aşı" or "Nakit" or "Yem" => Yesil,
        "Satışta" or "Veteriner" or "Muayene" or "Havale / EFT" or "Elektrik / Su" => Mavi,
        "Tedavi" or "Vadeli" or "Nakliye" => Turuncu,
        "Öldü" or "Ameliyat" or "İptal Edildi" => Kirmizi,
        "Satıldı" or "Diğer" or "Çiftlik Çalışanı" => Gri,
        "Kredi Kartı" or "Yönetici" or "İşçilik" or "Bakım / Malzeme" => Mor,
        _ => null
    };
}
