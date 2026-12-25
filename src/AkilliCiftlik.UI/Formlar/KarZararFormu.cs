using AkilliCiftlik.Business.Raporlama;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliCiftlik.UI.Formlar;

/// <summary>Seçilen dönemin gelir, gider ve net kârını; hayvan bazında gelir ve masrafları gösterir.</summary>
public class KarZararFormu : XtraForm, IYenilenebilir
{
    private readonly KarZararServisi _servis = new();
    private readonly OzetKarti _gelirKarti = new(MenuIkon.KarZarar, Tema.Yesil, "Toplam gelir");
    private readonly OzetKarti _giderKarti = new(MenuIkon.Gider, Tema.Turuncu, "Toplam gider");
    private readonly OzetKarti _netKarti = new(MenuIkon.Satis, Tema.Mor, "Net kâr");
    private readonly OzetKarti _genelKarti = new(MenuIkon.Ciftlik, Tema.Mavi, "Çiftlik geneli gider");
    private readonly DateEdit _baslangic = new(), _bitis = new();
    private readonly SpinEdit _sutFiyati = EditorYardimcisi.SayiEditor(0, 1000);
    private readonly ChartControl _grafik = new();
    private readonly GridControl _izgara = new();
    private readonly GridView _gorunum;
    private readonly TableLayoutPanel _tablo;
    private bool _yuklendi;

    public KarZararFormu()
    {
        Text = "Kâr / Zarar";
        _gorunum = new GridView(_izgara);
        _izgara.MainView = _gorunum;

        _tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 4, Padding = new Padding(16, 12, 16, 12) };
        for (int i = 0; i < 4; i++) _tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        _tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        _tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        _tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        _tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        Controls.Add(_tablo);

        var filtre = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = new Padding(5, 0, 5, 0) };
        Ekle(filtre, "Başlangıç", _baslangic, 130);
        Ekle(filtre, "Bitiş", _bitis, 130);
        Ekle(filtre, "Süt fiyatı (₺/L)", _sutFiyati, 100);
        _tablo.Controls.Add(filtre, 0, 0);
        _tablo.SetColumnSpan(filtre, 4);

        _tablo.Controls.Add(_gelirKarti, 0, 1);
        _tablo.Controls.Add(_giderKarti, 1, 1);
        _tablo.Controls.Add(_netKarti, 2, 1);
        _tablo.Controls.Add(_genelKarti, 3, 1);
        GenisEkle(_grafik, 2);
        GenisEkle(_izgara, 3);

        _baslangic.DateTime = new DateTime(DateTime.Today.Year, 1, 1);
        _bitis.DateTime = DateTime.Today;
        _sutFiyati.Value = KarZararServisi.AyarlardakiSutFiyati;
        foreach (var editor in new BaseEdit[] { _baslangic, _bitis, _sutFiyati })
            editor.EditValueChanged += (_, _) => Yenile();
        IzgarayiHazirla();
    }

    private static void Ekle(FlowLayoutPanel panel, string baslik, Control editor, int genislik)
    {
        panel.Controls.Add(new LabelControl { Text = baslik, Margin = new Padding(6, 13, 6, 0) });
        editor.Width = genislik;
        editor.Margin = new Padding(0, 6, 18, 0);
        panel.Controls.Add(editor);
    }

    private void GenisEkle(Control kontrol, int satir)
    {
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(8);
        _tablo.Controls.Add(kontrol, 0, satir);
        _tablo.SetColumnSpan(kontrol, 4);
    }

    private void IzgarayiHazirla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsView.ShowViewCaption = true;
        _gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.RowHeight = 32;
        _gorunum.Appearance.ViewCaption.Font = new Font("Segoe UI Semibold", 11);
        _gorunum.ViewCaption = "Hayvan Bazında (çiftlik geneli giderler hayvanlara dağıtılmaz)";

        Sutun(nameof(HayvanKarZarar.KupeNo), "Küpe No");
        Sutun(nameof(HayvanKarZarar.Ad), "Adı");
        Sutun(nameof(HayvanKarZarar.Tur), "Tür");
        Sutun(nameof(HayvanKarZarar.Durum), "Durum");
        Sutun(nameof(HayvanKarZarar.SutGeliri), "Süt Geliri", para: true);
        Sutun(nameof(HayvanKarZarar.SatisGeliri), "Satış Geliri", para: true);
        Sutun(nameof(HayvanKarZarar.SaglikGideri), "Sağlık Gideri", para: true);
        Sutun(nameof(HayvanKarZarar.DigerGider), "Diğer Gider", para: true);
        Sutun(nameof(HayvanKarZarar.Net), "Net", para: true);

        // Net değer: zararda kırmızı, kârda yeşil
        _gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == nameof(HayvanKarZarar.Net) && e.CellValue is decimal net)
                e.Appearance.ForeColor = net < 0 ? Tema.Kirmizi : Tema.Yesil;
        };
    }

    private void Sutun(string alan, string baslik, bool para = false)
    {
        var sutun = _gorunum.Columns.AddVisible(alan, baslik);
        if (!para) return;
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "c0";
        sutun.Summary.Add(SummaryItemType.Sum, alan, "{0:c0}");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _yuklendi = true;
        Yenile();
    }

    public void VerileriYenile() => Yenile();

    private void Yenile()
    {
        if (!_yuklendi) return;
        try
        {
            _tablo.BackColor = Tema.Zemin;
            var ozet = _servis.Hesapla(_baslangic.DateTime.Date, _bitis.DateTime.Date, _sutFiyati.Value);
            _gelirKarti.Deger = ozet.ToplamGelir.ToString("c0");
            _giderKarti.Deger = ozet.ToplamGider.ToString("c0");
            _netKarti.Deger = ozet.NetKar.ToString("c0");
            _genelKarti.Deger = ozet.GenelGider.ToString("c0");
            _izgara.DataSource = ozet.Hayvanlar;
            GrafigiCiz(_servis.Aylik(_sutFiyati.Value));
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
    }

    private void GrafigiCiz(List<AylikKarZarar> aylar)
    {
        _grafik.Series.Clear();
        _grafik.Titles.Clear();
        _grafik.Titles.Add(new ChartTitle { Text = "Son 6 Ay Gelir ve Gider (₺)", Font = new Font("Segoe UI Semibold", 11) });
        _grafik.BorderOptions.Visibility = DefaultBoolean.False;
        _grafik.BackColor = Tema.Yuzey;
        SeriEkle("Gelir", Tema.Yesil, aylar, a => a.Gelir);
        SeriEkle("Gider", Tema.Turuncu, aylar, a => a.Gider);
        _grafik.Legend.Visibility = DefaultBoolean.True;
        if (_grafik.Diagram is XYDiagram diyagram) diyagram.AxisY.Label.TextPattern = "{V:n0}";
    }

    private void SeriEkle(string ad, Color renk, List<AylikKarZarar> aylar, Func<AylikKarZarar, decimal> deger)
    {
        var seri = new Series(ad, ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var ay in aylar) seri.Points.Add(new SeriesPoint(ay.Ay, (double)deger(ay)));
        seri.View.Color = renk;
        _grafik.Series.Add(seri);
    }
}
