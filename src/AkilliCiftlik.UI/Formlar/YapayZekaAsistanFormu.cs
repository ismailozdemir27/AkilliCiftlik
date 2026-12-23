using AkilliCiftlik.Business.YapayZeka;
using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

/// <summary>
/// Doğal dille soru-cevap asistanı. Çiftliğin güncel verileri her soruda yapay zekaya bağlam olarak gönderilir.
/// </summary>
public class YapayZekaAsistanFormu : XtraForm
{
    private readonly MemoEdit _sohbet = new();
    private readonly TextEdit _soru = new();
    private readonly SimpleButton _gonder = new();
    private readonly LabelControl _durum = new();
    private CiftlikAsistani? _asistan;

    private static readonly string[] HazirSorular =
    {
        "Çiftliğimin genel durumunu özetle",
        "Yaklaşan aşı ve kontroller hangileri?",
        "Süt verimi düşen hayvan var mı?",
        "Satışa çıkarmak için hangi hayvanı önerirsin?"
    };

    public YapayZekaAsistanFormu()
    {
        Text = "Yapay Zeka Asistanı";

        _sohbet.Dock = DockStyle.Fill;
        _sohbet.Properties.ReadOnly = true;
        _sohbet.Properties.ScrollBars = ScrollBars.Vertical;
        _sohbet.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);

        var hazirPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10, 8, 10, 8) };
        foreach (var soru in HazirSorular)
        {
            var b = new SimpleButton { Text = soru, AutoSize = true, Margin = new Padding(3) };
            b.ImageOptions.SvgImage = Ikon.Fikir;
            b.ImageOptions.SvgImageSize = new Size(16, 16);
            b.Click += async (_, _) => await Sor(soru);
            hazirPanel.Controls.Add(b);
        }
        var temizle = new SimpleButton { Text = "Sohbeti Temizle", AutoSize = true, Margin = new Padding(3) };
        temizle.Click += (_, _) => { _asistan?.SohbetiTemizle(); _sohbet.Text = ""; Karsila(); };
        hazirPanel.Controls.Add(temizle);

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(12, 10, 12, 10), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        _soru.Dock = DockStyle.Fill;
        _soru.Properties.NullValuePrompt = "Çiftliğinizle ilgili bir soru yazın ve Enter'a basın...";
        _soru.Properties.Appearance.Font = new Font("Segoe UI", 11);
        _soru.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await Sor(_soru.Text);
        };
        _gonder.Text = "Gönder";
        _gonder.Dock = DockStyle.Right;
        _gonder.Width = 110;
        Tema.AnaButon(_gonder);
        _gonder.Click += async (_, _) => await Sor(_soru.Text);
        altPanel.Controls.Add(_soru);
        altPanel.Controls.Add(_gonder);

        _durum.Dock = DockStyle.Bottom;
        _durum.Padding = new Padding(8, 2, 2, 2);
        _durum.Appearance.ForeColor = Color.Gray;

        Controls.Add(_sohbet);
        Controls.Add(hazirPanel);
        Controls.Add(_durum);
        Controls.Add(altPanel);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _asistan = new CiftlikAsistani();
            _durum.Text = $"Bağlı model: {_asistan.SaglayiciAdi}  •  Yanıtlar veritabanındaki güncel kayıtlara dayanır.";
        }
        catch (Exception ex)
        {
            _durum.Text = "Yapay zeka yapılandırılmamış.";
            Yaz("Sistem", ex.Message);
        }
        Karsila();
    }

    private void Karsila() =>
        Yaz("Asistan", "Merhaba! Çiftliğinizdeki hayvanlar, sağlık kayıtları, süt üretimi ve pazar ilanları hakkında soru sorabilirsiniz.");

    private async Task Sor(string soru)
    {
        soru = soru.Trim();
        if (soru.Length == 0) return;
        if (_asistan is null)
        {
            Mesaj.Uyari("Yapay zeka yapılandırılmamış. appsettings.json dosyasına API anahtarını ekleyip uygulamayı yeniden başlatın.");
            return;
        }

        Yaz("Siz", soru);
        _soru.Text = "";
        _gonder.Enabled = _soru.Enabled = false;
        _durum.Text = "Yanıt hazırlanıyor...";
        try
        {
            Yaz("Asistan", await _asistan.SorAsync(soru));
            _durum.Text = $"Bağlı model: {_asistan.SaglayiciAdi}";
        }
        catch (Exception ex)
        {
            _durum.Text = "Hata oluştu.";
            Mesaj.Hata(ex);
        }
        finally
        {
            _gonder.Enabled = _soru.Enabled = true;
            _soru.Focus();
        }
    }

    private void Yaz(string kim, string metin)
    {
        var satirlar = metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        _sohbet.Text += $"{(_sohbet.Text.Length > 0 ? Environment.NewLine + Environment.NewLine : "")}▌ {kim}  ({DateTime.Now:HH:mm}){Environment.NewLine}{satirlar}";
        _sohbet.SelectionStart = _sohbet.Text.Length;
        _sohbet.ScrollToCaret();
    }
}
