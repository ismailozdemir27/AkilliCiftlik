using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>Yapay zeka çıktılarını okunaklı bir pencerede gösterir.</summary>
public class SonucFormu : XtraForm
{
    public SonucFormu(string baslik, string metin, string? altBilgi = null)
    {
        Text = baslik;
        Size = new Size(700, 560);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;

        var memo = new MemoEdit { Dock = DockStyle.Fill, Text = metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) };
        memo.Properties.ReadOnly = true;
        memo.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        memo.Properties.ScrollBars = ScrollBars.Vertical;

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(6) };
        var kapat = new SimpleButton { Text = "Kapat", Dock = DockStyle.Right, Width = 110, DialogResult = DialogResult.OK };
        var kopyala = new SimpleButton { Text = "Panoya Kopyala", Dock = DockStyle.Right, Width = 130 };
        kopyala.Click += (_, _) => { Clipboard.SetText(memo.Text); kopyala.Text = "Kopyalandı ✓"; };
        var bilgi = new LabelControl { Dock = DockStyle.Fill, Text = altBilgi ?? "Yapay zeka çıktısıdır; önemli kararlarda uzmana danışın." };
        bilgi.Appearance.ForeColor = Color.Gray;
        alt.Controls.Add(bilgi);
        alt.Controls.Add(kopyala);
        alt.Controls.Add(kapat);

        Controls.Add(memo);
        Controls.Add(alt);
        CancelButton = kapat;
    }

    public static void Goster(IWin32Window? sahip, string baslik, string metin, string? altBilgi = null)
    {
        using var form = new SonucFormu(baslik, metin, altBilgi);
        form.ShowDialog(sahip);
    }
}
