using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>
/// Menü ve kartlarda kullanılan tek renkli SVG ikonlar (Google Material Icons, Apache 2.0).
/// Renk parametre olarak verildiği için aynı çizim farklı zeminlerde kullanılabilir.
/// </summary>
public static class MenuIkon
{
    public const string Gosterge = "M3 13h8V3H3v10zm0 8h8v-6H3v6zm10 0h8V11h-8v10zm0-18v6h8V3h-8z";
    public const string Hayvan = "M4.5 7a2.5 2.5 0 1 0 0 5a2.5 2.5 0 1 0 0-5zM9 3a2.5 2.5 0 1 0 0 5a2.5 2.5 0 1 0 0-5zM15 3a2.5 2.5 0 1 0 0 5a2.5 2.5 0 1 0 0-5zM19.5 7a2.5 2.5 0 1 0 0 5a2.5 2.5 0 1 0 0-5zM17.34 14.86c-.87-1.02-1.6-1.89-2.48-2.91-.46-.54-1.05-1.08-1.75-1.32-.11-.04-.22-.07-.33-.09-.25-.04-.52-.04-.78-.04s-.53 0-.79.05c-.11.02-.22.05-.33.09-.7.24-1.28.78-1.75 1.32-.87 1.02-1.6 1.89-2.48 2.91-1.31 1.31-2.92 2.76-2.62 4.79.29 1.02 1.02 2.03 2.33 2.32.73.15 3.06-.44 5.54-.44h.18c2.48 0 4.81.58 5.54.44 1.31-.29 2.04-1.31 2.33-2.32.31-2.04-1.3-3.49-2.61-4.8z";
    public const string Saglik = "M19 3H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm-1 11h-4v4h-4v-4H6v-4h4V6h4v4h4v4z";
    public const string Sut = "M12 2c-5.33 4.55-8 8.48-8 11.8 0 4.98 3.8 8.2 8 8.2s8-3.22 8-8.2c0-3.32-2.67-7.25-8-11.8z";
    public const string Ciftlik = "M10 20v-6h4v6h5v-8h3L12 3 2 12h3v8z";
    public const string Ilan = "M21.41 11.58l-9-9C12.05 2.22 11.55 2 11 2H4c-1.1 0-2 .9-2 2v7c0 .55.22 1.05.59 1.42l9 9c.36.36.86.58 1.41.58.55 0 1.05-.22 1.41-.59l7-7c.37-.36.59-.86.59-1.41 0-.55-.23-1.06-.59-1.42zM5.5 7C4.67 7 4 6.33 4 5.5S4.67 4 5.5 4 7 4.67 7 5.5 6.33 7 5.5 7z";
    public const string Satis = "M7 18c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2zM1 2v2h2l3.6 7.59-1.35 2.45c-.16.28-.25.61-.25.96 0 1.1.9 2 2 2h12v-2H7.42c-.14 0-.25-.11-.25-.25l.03-.12.9-1.63h7.45c.75 0 1.41-.41 1.75-1.03L21.7 4H5.21l-.94-2H1zm16 16c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2z";
    public const string Musteri = "M16 11c1.66 0 3-1.34 3-3s-1.34-3-3-3-3 1.34-3 3 1.34 3 3 3zm-8 0c1.66 0 3-1.34 3-3S9.66 5 8 5 5 6.34 5 8s1.34 3 3 3zm0 2c-2.33 0-7 1.17-7 3.5V19h14v-2.5c0-2.33-4.67-3.5-7-3.5zm8 0c-.29 0-.62.02-.97.05 1.16.84 1.97 1.97 1.97 3.45V19h6v-2.5c0-2.33-4.67-3.5-7-3.5z";
    public const string Asistan = "M20 2H4c-1.1 0-2 .9-2 2v18l4-4h14c1.1 0 2-.9 2-2V4c0-1.1-.9-2-2-2zM6 9h12v2H6V9zm8 5H6v-2h8v2zm4-6H6V6h12v2z";
    public const string Takvim = "M17 12h-5v5h5v-5zM16 1v2H8V1H6v2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2h-1V1h-2zm3 18H5V8h14v11z";

    public static SvgImage Olustur(string cizim, Color renk)
    {
        var svg = $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\"><path fill=\"{ColorTranslator.ToHtml(Color.FromArgb(renk.R, renk.G, renk.B))}\" d=\"{cizim}\"/></svg>";
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        return SvgImage.FromStream(akis);
    }

    public static Image Resim(string cizim, Color renk, int boyut) =>
        SvgBitmap.Create(Olustur(cizim, renk)).Render(new Size(boyut, boyut), null);
}
