using AkilliCiftlik.UI.Formlar;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Ribbon;

namespace AkilliCiftlik.UI;

/// <summary>
/// Ana pencere: üstte Ribbon menü, altta sekmeli (tabbed) çalışma alanı.
/// Her modül ayrı bir sekmede açılır; aynı modül ikinci kez açılmaz, öne getirilir.
/// </summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _durumCubugu = new();

    public AnaForm()
    {
        Text = "Akıllı Çiftlik Yönetimi ve Canlı Hayvan Pazarı";
        WindowState = FormWindowState.Maximized;
        IsMdiContainer = true;

        _ribbon.RibbonStyle = RibbonControlStyle.Office2019;
        _ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        _ribbon.ShowToolbarCustomizeItem = false;
        Ribbon = _ribbon;
        StatusBar = _durumCubugu;
        _durumCubugu.Ribbon = _ribbon;

        var belgeYoneticisi = new DocumentManager { MdiParent = this, View = new TabbedView() };
        ((TabbedView)belgeYoneticisi.View).DocumentProperties.AllowFloat = false;

        // ---- Çiftlik Yönetimi ----
        var ciftlikSayfasi = Sayfa("Çiftlik Yönetimi");
        var genel = Grup(ciftlikSayfasi, "Genel");
        Buton(genel, "Gösterge Paneli", Ikon.Gosterge, () => Ac<GostergePaneliFormu>());
        var hayvancilik = Grup(ciftlikSayfasi, "Hayvancılık");
        Buton(hayvancilik, "Hayvanlar", Ikon.Hayvan, () => Ac<HayvanListeFormu>());
        Buton(hayvancilik, "Sağlık Kayıtları", Ikon.Saglik, () => Ac<SaglikListeFormu>());
        Buton(hayvancilik, "Süt Üretimi", Ikon.Sut, () => Ac<SutListeFormu>());
        var tanimlar = Grup(ciftlikSayfasi, "Tanımlar");
        Buton(tanimlar, "Çiftlikler", Ikon.Ciftlik, () => Ac<CiftlikListeFormu>());

        // ---- Canlı Hayvan Pazarı ----
        var pazarSayfasi = Sayfa("Canlı Hayvan Pazarı");
        var pazar = Grup(pazarSayfasi, "Pazar");
        Buton(pazar, "Pazar İlanları", Ikon.Ilan, () => Ac<IlanListeFormu>());
        Buton(pazar, "Satışlar", Ikon.Satis, () => Ac<SatisListeFormu>());
        Buton(pazar, "Müşteriler", Ikon.Musteri, () => Ac<MusteriListeFormu>());

        // ---- Yapay Zeka ----
        var yzSayfasi = Sayfa("Yapay Zeka");
        var yz = Grup(yzSayfasi, "Akıllı Asistan");
        Buton(yz, "Çiftlik Asistanı", Ikon.YapayZeka, () => Ac<YapayZekaAsistanFormu>());
        Buton(yz, "Sağlık Danışmanı", Ikon.Saglik, () =>
        {
            using var form = new SaglikDanismaFormu(null);
            form.ShowDialog(this);
        });

        // ---- Görünüm ----
        var gorunumSayfasi = Sayfa("Görünüm");
        var tema = Grup(gorunumSayfasi, "Tema");
        var temaGalerisi = new SkinRibbonGalleryBarItem();
        _ribbon.Items.Add(temaGalerisi);
        tema.ItemLinks.Add(temaGalerisi);

        _durumCubugu.ItemLinks.Add(new BarStaticItem { Caption = $"Veritabanı: SQLite   |   {DateTime.Today:dd MMMM yyyy}" });

        Controls.Add(_ribbon);
        Controls.Add(_durumCubugu);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Ac<GostergePaneliFormu>();
    }

    /// <summary>Generic metot: istenen formu açar, zaten açıksa öne getirir.</summary>
    private void Ac<TForm>() where TForm : Form, new()
    {
        var acik = MdiChildren.OfType<TForm>().FirstOrDefault();
        if (acik is not null)
        {
            acik.Activate();
            return;
        }
        var form = new TForm { MdiParent = this };
        form.Show();
    }

    private RibbonPage Sayfa(string baslik)
    {
        var sayfa = new RibbonPage(baslik);
        _ribbon.Pages.Add(sayfa);
        return sayfa;
    }

    private static RibbonPageGroup Grup(RibbonPage sayfa, string baslik)
    {
        var grup = new RibbonPageGroup(baslik) { AllowTextClipping = false };
        sayfa.Groups.Add(grup);
        return grup;
    }

    private BarButtonItem Buton(RibbonPageGroup grup, string baslik, SvgImage? ikon, Action tiklandi)
    {
        var buton = new BarButtonItem(_ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
        buton.ImageOptions.SvgImage = ikon;
        buton.ItemClick += (_, _) => tiklandi();
        grup.ItemLinks.Add(buton);
        return buton;
    }
}
