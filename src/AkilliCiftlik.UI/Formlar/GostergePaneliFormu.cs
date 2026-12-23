using AkilliCiftlik.Business.Raporlama;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliCiftlik.UI.Formlar;

/// <summary>Çiftliğin genel durumunu kartlar ve grafiklerle özetleyen ekran.</summary>
public class GostergePaneliFormu : XtraForm
{
    private readonly OzetServisi _ozet = new();
    private readonly LabelControl _hayvanKarti, _ilanKarti, _satisKarti, _kontrolKarti;
    private readonly ChartControl _turGrafigi = new(), _sutGrafigi = new(), _satisGrafigi = new();
    private readonly GridControl _kontrolIzgarasi = new();

    public GostergePaneliFormu()
    {
        Text = "Gösterge Paneli";

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3, Padding = new Padding(8) };
        for (int i = 0; i < 4; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        Controls.Add(tablo);

        _hayvanKarti = Kart(tablo, 0, Color.FromArgb(46, 125, 50));
        _ilanKarti = Kart(tablo, 1, Color.FromArgb(21, 101, 192));
        _satisKarti = Kart(tablo, 2, Color.FromArgb(106, 27, 154));
        _kontrolKarti = Kart(tablo, 3, Color.FromArgb(230, 81, 0));

        Yerlestir(tablo, _turGrafigi, 0, 1, 1);
        Yerlestir(tablo, _sutGrafigi, 1, 1, 3);
        Yerlestir(tablo, _satisGrafigi, 0, 2, 2);
        Yerlestir(tablo, _kontrolIzgarasi, 2, 2, 2);

        var ust = new PanelControl { Dock = DockStyle.Top, Height = 44, Padding = new Padding(4) };
        var yenile = new SimpleButton { Text = "Yenile", Dock = DockStyle.Left, Width = 110 };
        yenile.ImageOptions.SvgImage = Ikon.Yenile;
        yenile.ImageOptions.SvgImageSize = new Size(20, 20);
        yenile.Click += (_, _) => Yenile();
        ust.Controls.Add(yenile);
        Controls.Add(ust);

        var gorunum = new GridView(_kontrolIzgarasi);
        _kontrolIzgarasi.MainView = gorunum;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowViewCaption = true;
        gorunum.ViewCaption = "Yaklaşan / Geciken Sağlık Kontrolleri (30 gün)";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void Yenile()
    {
        try
        {
            var hayvanlar = _ozet.MevcutHayvanlar();
            var kontroller = _ozet.YaklasanKontroller();

            _hayvanKarti.Text = $"<size=+10><b>{hayvanlar.Count}</b></size><br>Mevcut Hayvan";
            _ilanKarti.Text = $"<size=+10><b>{_ozet.AktifIlanSayisi()}</b></size><br>Aktif Pazar İlanı";
            _satisKarti.Text = $"<size=+10><b>{_ozet.ToplamSatisTutari():c0}</b></size><br>Toplam Satış";
            _kontrolKarti.Text = $"<size=+10><b>{kontroller.Count}</b></size><br>Yaklaşan Sağlık Kontrolü";

            GrafikCiz(_turGrafigi, "Türlere Göre Hayvanlar", ViewType.Doughnut, _ozet.TureGoreHayvanSayisi(), "{A}: {V}");
            GrafikCiz(_sutGrafigi, "Günlük Toplam Süt Üretimi (L, son 30 gün)", ViewType.Spline, _ozet.GunlukSutUretimi(), null);
            GrafikCiz(_satisGrafigi, "Aylık Satış Tutarı (₺)", ViewType.Bar, _ozet.AylikSatislar(), "{V:c0}");

            _kontrolIzgarasi.DataSource = kontroller.Select(k => new
            {
                Tarih = k.SonrakiKontrolTarihi,
                Hayvan = k.Hayvan?.GorunenAd,
                Islem = k.IslemTuru.Aciklama(),
                k.Aciklama
            }).ToList();
            var gorunum = (GridView)_kontrolIzgarasi.MainView;
            if (gorunum.Columns["Islem"] is { } islem) islem.Caption = "İşlem";
            if (gorunum.Columns["Aciklama"] is { } aciklama) aciklama.Caption = "Açıklama";
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
    }

    private static void GrafikCiz(ChartControl grafik, string baslik, ViewType tur, List<SayiOgesi> veriler, string? etiket)
    {
        grafik.Series.Clear();
        grafik.Titles.Clear();
        grafik.Titles.Add(new ChartTitle { Text = baslik, Font = new Font("Segoe UI", 11, FontStyle.Bold) });

        var seri = new Series(baslik, tur);
        foreach (var v in veriler)
            seri.Points.Add(new SeriesPoint(v.Etiket, (double)v.Deger));
        seri.LabelsVisibility = etiket is null ? DefaultBoolean.False : DefaultBoolean.True;
        if (etiket is not null) seri.Label.TextPattern = etiket;
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = tur == ViewType.Doughnut ? DefaultBoolean.True : DefaultBoolean.False;
    }

    private static LabelControl Kart(TableLayoutPanel tablo, int sutun, Color renk)
    {
        var kart = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            AllowHtmlString = true,
            Margin = new Padding(6),
            Padding = new Padding(14, 6, 6, 6)
        };
        kart.Appearance.BackColor = renk;
        kart.Appearance.ForeColor = Color.White;
        kart.Appearance.Font = new Font("Segoe UI", 11);
        kart.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        kart.Appearance.TextOptions.WordWrap = WordWrap.Wrap; // <br> satır sonları için gerekli
        tablo.Controls.Add(kart, sutun, 0);
        return kart;
    }

    private static void Yerlestir(TableLayoutPanel tablo, Control kontrol, int sutun, int satir, int genislik)
    {
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(6);
        tablo.Controls.Add(kontrol, sutun, satir);
        tablo.SetColumnSpan(kontrol, genislik);
    }
}
