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
public class GostergePaneliFormu : XtraForm, IYenilenebilir
{
    private readonly OzetServisi _ozet = new();
    private readonly OzetKarti _hayvanKarti = new(MenuIkon.Hayvan, Tema.Yesil, "Mevcut hayvan");
    private readonly OzetKarti _ilanKarti = new(MenuIkon.Ilan, Tema.Mavi, "Aktif pazar ilanı");
    private readonly OzetKarti _satisKarti = new(MenuIkon.Satis, Tema.Mor, "Toplam satış");
    private readonly OzetKarti _kontrolKarti = new(MenuIkon.Takvim, Tema.Turuncu, "Yaklaşan sağlık kontrolü");
    private readonly TableLayoutPanel _tablo;
    private readonly ChartControl _turGrafigi = new(), _sutGrafigi = new(), _satisGrafigi = new();
    private readonly GridControl _kontrolIzgarasi = new();

    public GostergePaneliFormu()
    {
        Text = "Gösterge Paneli";

        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3, Padding = new Padding(16, 12, 16, 12) };
        for (int i = 0; i < 4; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        Controls.Add(tablo);
        _tablo = tablo;

        tablo.Controls.Add(_hayvanKarti, 0, 0);
        tablo.Controls.Add(_ilanKarti, 1, 0);
        tablo.Controls.Add(_satisKarti, 2, 0);
        tablo.Controls.Add(_kontrolKarti, 3, 0);

        Yerlestir(tablo, _turGrafigi, 0, 1, 1);
        Yerlestir(tablo, _sutGrafigi, 1, 1, 3);
        Yerlestir(tablo, _satisGrafigi, 0, 2, 2);
        Yerlestir(tablo, _kontrolIzgarasi, 2, 2, 2);

        var gorunum = new GridView(_kontrolIzgarasi);
        _kontrolIzgarasi.MainView = gorunum;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowViewCaption = true;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.RowHeight = 32;
        gorunum.Appearance.ViewCaption.Font = new Font("Segoe UI Semibold", 11);
        gorunum.ViewCaption = "Yaklaşan / Geciken Sağlık Kontrolleri (30 gün)";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    public void VerileriYenile() => Yenile();

    private void Yenile()
    {
        try
        {
            _tablo.BackColor = Tema.Zemin;
            var hayvanlar = _ozet.MevcutHayvanlar();
            var kontroller = _ozet.YaklasanKontroller();

            _hayvanKarti.Deger = hayvanlar.Count.ToString();
            _ilanKarti.Deger = _ozet.AktifIlanSayisi().ToString();
            _satisKarti.Deger = _ozet.ToplamSatisTutari().ToString("c0");
            _kontrolKarti.Deger = kontroller.Count.ToString();

            GrafikCiz(_turGrafigi, "Türlere Göre Hayvanlar", ViewType.Doughnut, _ozet.TureGoreHayvanSayisi(), "{A}: {V}");
            GrafikCiz(_sutGrafigi, "Günlük Toplam Süt Üretimi (L, son 30 gün)", ViewType.SplineArea, _ozet.GunlukSutUretimi().SkipWhile(x => x.Deger == 0).ToList(), null);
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
        grafik.Titles.Add(new ChartTitle { Text = baslik, Font = new Font("Segoe UI Semibold", 11) });

        var seri = new Series(baslik, tur);
        if (tur == ViewType.Bar) seri.ArgumentScaleType = ScaleType.Qualitative; // aylar tarih değil kategori: çubuklar geniş çizilir
        foreach (var v in veriler)
            seri.Points.Add(new SeriesPoint(v.Etiket, (double)v.Deger));
        seri.LabelsVisibility = etiket is null ? DefaultBoolean.False : DefaultBoolean.True;
        if (etiket is not null) seri.Label.TextPattern = etiket;
        grafik.Series.Add(seri);
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.BackColor = Tema.Yuzey;
        if (seri.View is DoughnutSeriesView halka)
        {
            halka.HoleRadiusPercent = 65;
            Color[] renkler = [Tema.Yesil, Tema.Turuncu, Tema.Mavi, Tema.Mor, Tema.Kirmizi, Tema.Gri];
            for (int i = 0; i < seri.Points.Count; i++) seri.Points[i].Color = renkler[i % renkler.Length];
        }
        else seri.View.Color = tur == ViewType.Bar ? Tema.Mor : Tema.Yesil;
        if (seri.View is SplineAreaSeriesView alan) alan.Transparency = 170;
        grafik.Legend.Visibility = tur == ViewType.Doughnut ? DefaultBoolean.True : DefaultBoolean.False;
    }

    private static void Yerlestir(TableLayoutPanel tablo, Control kontrol, int sutun, int satir, int genislik)
    {
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(8);
        tablo.Controls.Add(kontrol, sutun, satir);
        tablo.SetColumnSpan(kontrol, genislik);
    }
}
