using AkilliCiftlik.UI.Ortak;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace AkilliCiftlik.UI.Raporlar;

/// <summary>
/// Yazdırılabilir belgelerin ortak atası (DevExpress XtraReport). Sayfa ayarları, başlık ve
/// tablo çizimi burada; alt sınıflar yalnızca içeriği ekler. Ölçüler milimetrenin onda biridir.
/// </summary>
public abstract class BelgeBase : XtraReport
{
    private const string YaziTipi = "Segoe UI";
    // Milimetrenin onda biri = 254 DPI. Öğeler oluşturulurken belirtilmezse 100 DPI kabul edilip büyütülür.
    private const float Olcu = 254;
    private readonly DetailBand _govde = new() { Dpi = Olcu, HeightF = 0 };
    private float _y;

    protected float Genislik { get; }

    protected BelgeBase(string belgeAdi, DXPaperKind kagit, bool yatay)
    {
        DisplayName = belgeAdi; // PDF kaydederken önerilen dosya adı
        ReportUnit = ReportUnit.TenthsOfAMillimeter;
        PaperKind = kagit;
        Landscape = yatay;
        Margins = new DXMargins(150, 150, 120, 120);
        Genislik = PageWidth - Margins.Left - Margins.Right - 2;
        Bands.Add(new TopMarginBand { Dpi = Olcu, HeightF = 120 });
        Bands.Add(_govde);
        Bands.Add(new BottomMarginBand { Dpi = Olcu, HeightF = 120 });
    }

    /// <summary>Önizleme penceresini açar; oradan PDF'e aktarılabilir veya yazdırılabilir.</summary>
    public void Goster() => this.ShowRibbonPreviewDialog();

    protected void Bosluk(float yukseklik) => _y += yukseklik;

    protected void BaslikEkle(string metin, string altMetin)
    {
        Ekle(Etiket(metin, 0, Genislik, 100, 18, DXFontStyle.Bold, Tema.Yesil));
        _y += 95;
        Ekle(Etiket(altMetin, 0, Genislik, 55, 9, DXFontStyle.Regular, Color.DimGray));
        _y += 65;
        Ekle(new XRLine { Dpi = Olcu, BoundsF = new RectangleF(0, _y, Genislik, 10), LineWidth = 3, ForeColor = Tema.Yesil });
        _y += 30;
    }

    protected void AltBaslikEkle(string metin)
    {
        Ekle(Etiket(metin, 0, Genislik, 65, 11, DXFontStyle.Bold, Tema.Yesil));
        _y += 70;
    }

    protected void ParagrafEkle(string metin, float yukseklik)
    {
        Ekle(Etiket(metin, 0, Genislik, yukseklik, 10, DXFontStyle.Regular, Color.Black));
        _y += yukseklik;
    }

    /// <summary>Solda alan adı, sağda değeri olan iki sütunlu bilgi tablosu.</summary>
    protected void BilgiTablosuEkle(float genislik, params (string Ad, string? Deger)[] satirlar) =>
        TabloEkle(genislik, [0.32f, 0.68f], satirlar.Select(s => new[] { s.Ad, s.Deger ?? "-" }), ilkSutunKalin: true);

    protected void TabloEkle(float genislik, float[] oranlar, IEnumerable<string[]> satirlar, bool ilkSutunKalin = false, bool ilkSatirBaslik = false)
    {
        const float satirYuksekligi = 65;
        var tablo = new XRTable { Dpi = Olcu, Borders = BorderSide.All, BorderColor = Color.Silver };
        tablo.BeginInit();
        foreach (var hucreler in satirlar)
        {
            var baslikMi = ilkSatirBaslik && tablo.Rows.Count == 0;
            var satir = new XRTableRow { Dpi = Olcu, HeightF = satirYuksekligi };
            for (int i = 0; i < hucreler.Length; i++)
                satir.Cells.Add(new XRTableCell
                {
                    Dpi = Olcu, Text = hucreler[i], Weight = oranlar[i], TextAlignment = TextAlignment.MiddleLeft,
                    Padding = new PaddingInfo(15, 8, 0, 0, 254),
                    BackColor = baslikMi || (ilkSutunKalin && i == 0) ? Color.FromArgb(235, 244, 239) : Color.White,
                    Font = new DXFont(YaziTipi, 9.5f, baslikMi || (ilkSutunKalin && i == 0) ? DXFontStyle.Bold : DXFontStyle.Regular)
                });
            tablo.Rows.Add(satir);
        }
        tablo.BoundsF = new RectangleF(0, _y, genislik, satirYuksekligi * tablo.Rows.Count);
        tablo.EndInit();
        Ekle(tablo);
        _y += satirYuksekligi * tablo.Rows.Count;
    }

    protected void QrKodEkle(string icerik, float x, float y, float boyut) => _govde.Controls.Add(new XRBarCode
    {
        Dpi = Olcu, BoundsF = new RectangleF(x, y, boyut, boyut), Text = icerik, ShowText = false, AutoModule = true,
        Alignment = TextAlignment.MiddleCenter, Padding = new PaddingInfo(0, 0, 0, 0, 254),
        Symbology = new DevExpress.XtraPrinting.BarCode.QRCodeGenerator
        {
            CompactionMode = DevExpress.XtraPrinting.BarCode.QRCodeCompactionMode.Byte, // Türkçe karakterler için
            ErrorCorrectionLevel = DevExpress.XtraPrinting.BarCode.QRCodeErrorCorrectionLevel.M
        }
    });

    protected void ImzaAlaniEkle(string sol, string sag)
    {
        var genislik = Genislik / 2 - 60;
        foreach (var (metin, x) in new[] { (sol, 0f), (sag, Genislik - genislik) })
        {
            var etiket = Etiket(metin, x, genislik, 130, 10, DXFontStyle.Regular, Color.Black);
            etiket.TextAlignment = TextAlignment.TopCenter;
            Ekle(etiket);
            Ekle(new XRLine { Dpi = Olcu, BoundsF = new RectangleF(x + 80, _y + 260, genislik - 160, 8), ForeColor = Color.Gray });
        }
        _y += 280;
    }

    protected float SimdikiY => _y;

    private XRLabel Etiket(string metin, float x, float genislik, float yukseklik, float punto, DXFontStyle stil, Color renk) => new()
    {
        Dpi = Olcu, Text = metin, BoundsF = new RectangleF(x, _y, genislik, yukseklik), Font = new DXFont(YaziTipi, punto, stil),
        ForeColor = renk, Multiline = true, Padding = new PaddingInfo(0, 0, 0, 0, 254)
    };

    private void Ekle(XRControl kontrol) => _govde.Controls.Add(kontrol);
}
