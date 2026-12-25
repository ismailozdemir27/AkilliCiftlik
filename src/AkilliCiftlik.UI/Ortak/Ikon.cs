using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>DevExpress'in hazır SVG ikon kütüphanesinden ikon getirir.</summary>
public static class Ikon
{
    public static SvgImage? Getir(string yol)
    {
        try { return ImageResourceCache.Default.GetSvgImage("svgimages/" + yol.Replace(" ", "%20")); }
        catch { return null; }
    }

    public static SvgImage? Ekle => Getir("icon builder/actions_add.svg");
    public static SvgImage? Duzenle => Getir("icon builder/actions_edit.svg");
    public static SvgImage? Sil => Getir("icon builder/actions_delete.svg");
    public static SvgImage? Yenile => Getir("icon builder/actions_refresh.svg");
    public static SvgImage? Excel => Getir("export/exporttoxlsx.svg");
    public static SvgImage? Kaydet => Getir("save/save.svg");
    public static SvgImage? Iptal => Getir("outlook inspired/cancel.svg");
    public static SvgImage? YapayZeka => Getir("miscellaneous/ai.svg");
    public static SvgImage? Hayvan => Getir("business objects/bo_product.svg");
    public static SvgImage? Ciftlik => Getir("business objects/bo_address.svg");
    public static SvgImage? Saglik => Getir("business objects/bo_attention.svg");
    public static SvgImage? Sut => Getir("icon builder/business_linearchart.svg");
    public static SvgImage? Ilan => Getir("icon builder/shopping_promotion.svg");
    public static SvgImage? Satis => Getir("icon builder/shopping_sales.svg");
    public static SvgImage? Musteri => Getir("business objects/bo_customer.svg");
    public static SvgImage? Gosterge => Getir("business objects/bo_dashboard.svg");
    public static SvgImage? Fikir => Getir("icon builder/business_idea.svg");
    public static SvgImage? Hesap => Getir("icon builder/business_calculator.svg");
    public static SvgImage? Belge => Getir("export/exporttopdf.svg");
    public static SvgImage? Yazdir => Getir("icon builder/actions_print.svg");
}
