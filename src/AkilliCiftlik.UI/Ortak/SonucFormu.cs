using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>Yapay zeka çıktılarını okunaklı bir pencerede gösterir.</summary>
public class SonucFormu : XtraForm
{
    public SonucFormu(string baslik, string metin, string? altBilgi = null)
    {
        Text = baslik;
        Size = new Size(760, 580);
        MinimumSize = new Size(680, 360);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        IconOptions.SvgImage = MenuIkon.Olustur(MenuIkon.Hayvan, Tema.Yesil);

        var memo = new MemoEdit { Dock = DockStyle.Fill, Text = YapayZekaMetni.Duzelt(metin) };
        memo.Properties.ReadOnly = true;
        memo.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        memo.Properties.ScrollBars = ScrollBars.Vertical;

        var kapat = new SimpleButton { Text = "Kapat", Dock = DockStyle.Fill, DialogResult = DialogResult.OK };
        var kopyala = new SimpleButton { Text = "Panoya Kopyala", Dock = DockStyle.Fill };
        kopyala.Click += (_, _) => { Clipboard.SetText(memo.Text); kopyala.Text = "Kopyalandı ✓"; };

        // Etiket kendi boyunu metne göre büyütüp butonların üstüne taşmasın; sığmazsa alt satıra geçsin.
        var bilgi = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Text = altBilgi ?? "Yapay zeka çıktısıdır; önemli kararlarda uzmana danışın."
        };
        bilgi.Appearance.ForeColor = Color.Gray;
        bilgi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        bilgi.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        // Alt çubuk üç sütun: açıklama kalan yeri alır, butonların yeri sabittir.
        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(150)));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(110)));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tablo.Controls.Add(bilgi, 0, 0);
        tablo.Controls.Add(kopyala, 1, 0);
        tablo.Controls.Add(kapat, 2, 0);

        var alt = new PanelControl
        {
            Dock = DockStyle.Bottom, Height = LogicalToDeviceUnits(56),
            Padding = new Padding(10, 6, 6, 6), BorderStyle = BorderStyles.NoBorder
        };
        alt.Controls.Add(tablo);

        Controls.Add(memo);
        Controls.Add(alt);
        CancelButton = kapat;
        ActiveControl = kapat; // açılışta metnin tamamı seçili görünmesin
    }

    public static void Goster(IWin32Window? sahip, string baslik, string metin, string? altBilgi = null)
    {
        using var form = new SonucFormu(baslik, metin, altBilgi);
        form.ShowDialog(sahip);
    }
}
