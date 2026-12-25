using System.ComponentModel;
using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Formlar;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Utils;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliCiftlik.UI;

/// <summary>
/// Ana pencere: solda menü (AccordionControl), üstte sayfa başlığı, ortada seçilen ekran.
/// Açılan ekranlar saklanır; menüden tekrar seçilince yeniden oluşturulmaz, verisi tazelenir.
/// </summary>
public class AnaForm : XtraForm
{
    private readonly AccordionControl _menu = new();
    private readonly PanelControl _solPanel = Panel(DockStyle.Left);
    private readonly PanelControl _baslikCubugu = Panel(DockStyle.Top);
    private readonly PanelControl _icerik = Panel(DockStyle.Fill);
    private readonly LabelControl _baslik = new(), _altBaslik = new();
    private readonly SimpleButton _temaButonu = new();
    private readonly Dictionary<Type, Form> _ekranlar = new();
    private Action? _ilkEkraniAc;
    private AccordionControlElement? _acikEkranOgesi;

    /// <summary>Pencere "Çıkış" ile mi kapandı? Öyleyse tekrar giriş ekranı gösterilir.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool OturumKapatildi { get; private set; }

    public AnaForm()
    {
        Text = "Akıllı Çiftlik Yönetimi ve Canlı Hayvan Pazarı";
        MinimumSize = new Size(1100, 680);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        IconOptions.SvgImage = MenuIkon.Olustur(MenuIkon.Hayvan, Tema.Yesil);

        MenuyuOlustur();
        BaslikCubugunuOlustur();

        Controls.Add(_icerik);
        Controls.Add(_baslikCubugu);
        Controls.Add(_solPanel);
        RenkleriUygula();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _ilkEkraniAc?.Invoke();
    }

    // ---------- Menü ----------

    private void MenuyuOlustur()
    {
        _solPanel.Width = 250;

        var logo = new LabelControl
        {
            Text = "Akıllı Çiftlik",
            Dock = DockStyle.Top,
            Height = 76,
            AutoSizeMode = LabelAutoSizeMode.None,
            ImageAlignToText = ImageAlignToText.LeftCenter,
            IndentBetweenImageAndText = 10,
            Padding = new Padding(18, 0, 0, 0)
        };
        logo.Appearance.Font = new Font("Segoe UI Semibold", 15f);
        logo.Appearance.ForeColor = Color.White;
        logo.Appearance.BackColor = Tema.MenuZemin;
        logo.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        logo.ImageOptions.SvgImage = MenuIkon.Olustur(MenuIkon.Hayvan, Color.White);
        logo.ImageOptions.SvgImageSize = new Size(30, 30);
        logo.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;

        _menu.Dock = DockStyle.Fill;
        _menu.ShowFilterControl = ShowFilterControl.Never;
        _menu.AllowItemSelection = true;
        _menu.ExpandElementMode = ExpandElementMode.Multiple;
        _menu.ScrollBarMode = ScrollBarMode.Hidden; // sığmazsa fare tekerleğiyle kayar
        _menu.DistanceBetweenRootGroups = 0;

        // Kullanıcının rolüne kapalı ekranlar menüye hiç eklenmez.
        var genel = MenuGrubu("ÇİFTLİK YÖNETİMİ");
        MenuOgesi<GostergePaneliFormu>(Modul.Gosterge, genel, "Gösterge Paneli", "Çiftliğin genel durumu", MenuIkon.Gosterge);
        MenuOgesi<HayvanListeFormu>(Modul.Hayvanlar, genel, "Hayvanlar", "Kayıtlı hayvanlar ve tahmini değerleri", MenuIkon.Hayvan);
        MenuOgesi<SaglikListeFormu>(Modul.Saglik, genel, "Sağlık Kayıtları", "Aşı, tedavi ve muayene takibi", MenuIkon.Saglik);
        MenuOgesi<SutListeFormu>(Modul.Sut, genel, "Süt Üretimi", "Günlük süt miktarları", MenuIkon.Sut);
        MenuOgesi<CiftlikListeFormu>(Modul.Ciftlikler, genel, "Çiftlikler", "Çiftlik tanımları", MenuIkon.Ciftlik);

        var pazar = MenuGrubu("CANLI HAYVAN PAZARI");
        MenuOgesi<IlanListeFormu>(Modul.Ilanlar, pazar, "Pazar İlanları", "Satışa çıkarılan hayvanlar", MenuIkon.Ilan);
        MenuOgesi<SatisListeFormu>(Modul.Satislar, pazar, "Satışlar", "Tamamlanan satışlar ve ciro", MenuIkon.Satis);
        MenuOgesi<MusteriListeFormu>(Modul.Musteriler, pazar, "Müşteriler", "Alıcı bilgileri", MenuIkon.Musteri);

        var finans = MenuGrubu("FİNANS");
        MenuOgesi<GiderListeFormu>(Modul.Giderler, finans, "Giderler", "Yem, işçilik ve diğer masraflar", MenuIkon.Gider);
        MenuOgesi<KarZararFormu>(Modul.KarZarar, finans, "Kâr / Zarar", "Dönemin gelir, gider ve net kârı", MenuIkon.KarZarar);

        var yz = MenuGrubu("YAPAY ZEKA");
        MenuOgesi<YapayZekaAsistanFormu>(Modul.Asistan, yz, "Çiftlik Asistanı", "Çiftliğiniz hakkında soru sorun", MenuIkon.Asistan);
        if (Oturum.Gorebilir(Modul.SaglikDanismani))
        {
            var danisman = MenuOgesiOlustur(yz, "Sağlık Danışmanı", MenuIkon.Saglik);
            danisman.Click += (_, _) =>
            {
                using var form = new SaglikDanismaFormu(null);
                form.ShowDialog(this);
                _menu.SelectedElement = _acikEkranOgesi; // pencere kapanınca menüde açık olan ekran seçili kalsın
            };
        }

        var sistem = MenuGrubu("SİSTEM");
        MenuOgesi<KullaniciListeFormu>(Modul.Kullanicilar, sistem, "Kullanıcılar", "Giriş yapabilen kişiler ve rolleri", MenuIkon.Kullanici);

        foreach (var grup in _menu.Elements)
            grup.Visible = grup.Elements.Count > 0;

        _solPanel.Controls.Add(_menu);
        _solPanel.Controls.Add(logo);
        _solPanel.Controls.Add(KullaniciPaneli());
    }

    /// <summary>Menünün altında oturumu açık kişi, rolü ve çıkış butonu.</summary>
    private PanelControl KullaniciPaneli()
    {
        var panel = Panel(DockStyle.Bottom);
        panel.Height = 60;
        panel.Padding = new Padding(18, 11, 14, 11);
        Zemin(panel, Tema.MenuUzeri);

        var kisi = new LabelControl
        {
            Text = $"{Oturum.Aktif?.AdSoyad}\n{Oturum.Aktif?.Rol.Aciklama()}",
            Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None
        };
        kisi.Appearance.ForeColor = Tema.MenuYazi;
        kisi.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        var cikis = new SimpleButton { Text = "Çıkış", Dock = DockStyle.Right, Width = 90, AllowFocus = false };
        cikis.Click += (_, _) =>
        {
            OturumKapatildi = true;
            Oturum.Kapat();
            Close();
        };
        panel.Controls.Add(kisi);
        panel.Controls.Add(cikis);
        return panel;
    }

    private AccordionControlElement MenuGrubu(string metin)
    {
        var grup = new AccordionControlElement(ElementStyle.Group) { Text = metin, Height = 26, Expanded = true, HeaderVisible = true };
        _menu.Elements.Add(grup);
        return grup;
    }

    private static AccordionControlElement MenuOgesiOlustur(AccordionControlElement grup, string metin, string cizim)
    {
        var oge = new AccordionControlElement(ElementStyle.Item) { Text = metin, Height = 24 };
        oge.ImageOptions.SvgImage = MenuIkon.Olustur(cizim, Tema.MenuYazi);
        oge.ImageOptions.SvgImageSize = new Size(20, 20);
        oge.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
        grup.Elements.Add(oge);
        return oge;
    }

    /// <summary>Yetki varsa menüye ekran ekler. Eklenen ilk ekran uygulama açılınca gösterilir.</summary>
    private void MenuOgesi<TForm>(Modul modul, AccordionControlElement grup, string metin, string aciklama, string cizim)
        where TForm : Form, new()
    {
        if (!Oturum.Gorebilir(modul)) return;
        var oge = MenuOgesiOlustur(grup, metin, cizim);
        void EkraniAc()
        {
            _menu.SelectedElement = _acikEkranOgesi = oge;
            _baslik.Text = metin;
            _altBaslik.Text = aciklama;
            Ac<TForm>();
        }
        oge.Click += (_, _) => EkraniAc();
        _ilkEkraniAc ??= EkraniAc;
    }

    // ---------- Başlık çubuğu ----------

    private void BaslikCubugunuOlustur()
    {
        _baslikCubugu.Height = 76;
        _baslikCubugu.Padding = new Padding(24, 12, 24, 12);

        _baslik.Dock = DockStyle.Top;
        _baslik.Appearance.Font = new Font("Segoe UI Semibold", 16f);
        _altBaslik.Dock = DockStyle.Top;
        _altBaslik.Appearance.Font = new Font("Segoe UI", 9.5f);

        _temaButonu.Dock = DockStyle.Right;
        _temaButonu.Width = 110;
        _temaButonu.AllowFocus = false;
        _temaButonu.Click += (_, _) =>
        {
            Tema.Uygula(!Tema.KoyuMu);
            RenkleriUygula();
            foreach (var ekran in _ekranlar.Values) ekran.Invalidate(true);
            (EtkinEkran as IYenilenebilir)?.VerileriYenile();
        };

        var tarih = new LabelControl { Text = $"{DateTime.Today:dd MMMM yyyy, dddd}", Dock = DockStyle.Right, Padding = new Padding(0, 0, 18, 0) };
        tarih.AutoSizeMode = LabelAutoSizeMode.None;
        tarih.Width = 230;
        tarih.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        tarih.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        _baslikCubugu.Controls.Add(_altBaslik);
        _baslikCubugu.Controls.Add(_baslik);
        _baslikCubugu.Controls.Add(tarih);
        // Buton başlık çubuğunu tamamen kaplamasın diye üstten ve alttan boşluklu bir panele konur.
        var temaPaneli = Panel(DockStyle.Right);
        temaPaneli.Width = 110;
        temaPaneli.Padding = new Padding(0, 8, 0, 8);
        temaPaneli.Controls.Add(_temaButonu);
        _baslikCubugu.Controls.Add(temaPaneli);
    }

    private void RenkleriUygula()
    {
        Zemin(_solPanel, Tema.MenuZemin);
        Zemin(_baslikCubugu, Tema.Yuzey);
        Zemin(_icerik, Tema.Zemin);
        _baslik.Appearance.ForeColor = Tema.Yazi;
        _altBaslik.Appearance.ForeColor = Tema.SilikYazi;
        _temaButonu.Text = Tema.KoyuMu ? "Açık Tema" : "Koyu Tema";

        var g = _menu.Appearance;
        g.AccordionControl.BackColor = Tema.MenuZemin;
        g.AccordionControl.Options.UseBackColor = true;
        Renk(g.Group.Normal, Tema.MenuZemin, Tema.MenuBaslik);
        Renk(g.Group.Hovered, Tema.MenuZemin, Tema.MenuBaslik);
        Renk(g.Group.Pressed, Tema.MenuZemin, Tema.MenuBaslik);
        Renk(g.Item.Normal, Tema.MenuZemin, Tema.MenuYazi);
        Renk(g.Item.Hovered, Tema.MenuUzeri, Color.White);
        Renk(g.Item.Pressed, Tema.MenuSecili, Color.White);
        g.Group.Normal.Font = g.Group.Hovered.Font = g.Group.Pressed.Font = new Font("Segoe UI Semibold", 8.5f);
        g.Item.Normal.Font = g.Item.Hovered.Font = g.Item.Pressed.Font = new Font("Segoe UI", 10f);
    }

    private static void Renk(AppearanceObject g, Color zemin, Color yazi)
    {
        g.BackColor = zemin;
        g.ForeColor = yazi;
        g.Options.UseBackColor = g.Options.UseForeColor = g.Options.UseFont = true;
    }

    private static void Zemin(PanelControl panel, Color renk)
    {
        panel.Appearance.BackColor = renk;
        panel.Appearance.Options.UseBackColor = true;
    }

    private static PanelControl Panel(DockStyle dock) => new() { Dock = dock, BorderStyle = BorderStyles.NoBorder };

    // ---------- Ekranlar ----------

    private Form? EtkinEkran => _ekranlar.Values.FirstOrDefault(f => f.Visible);

    /// <summary>Generic metot: istenen ekranı içerik alanında açar, daha önce açıldıysa tazeleyip öne getirir.</summary>
    private void Ac<TForm>() where TForm : Form, new()
    {
        if (EtkinEkran is TForm) { (EtkinEkran as IYenilenebilir)?.VerileriYenile(); return; }

        var yeni = !_ekranlar.TryGetValue(typeof(TForm), out var ekran);
        if (yeni)
        {
            ekran = new TForm { TopLevel = false, FormBorderStyle = FormBorderStyle.None, Dock = DockStyle.Fill };
            _ekranlar[typeof(TForm)] = ekran;
            _icerik.Controls.Add(ekran);
        }
        var onceki = EtkinEkran;
        ekran!.Show();
        ekran.BringToFront();
        onceki?.Hide();
        if (!yeni) (ekran as IYenilenebilir)?.VerileriYenile();
    }
}
