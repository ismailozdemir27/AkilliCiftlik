using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliCiftlik.UI.Formlar;

/// <summary>Giriş ve ilk kurulum ekranlarının ortak görünümü: solda amblem, sağda alanlar.</summary>
public abstract class GirisFormuBase : XtraForm
{
    private readonly TableLayoutPanel _alanlar;

    protected GirisFormuBase(string baslik, string aciklama, string butonMetni, int yukseklik)
    {
        Text = "Akıllı Çiftlik";
        IconOptions.SvgImage = MenuIkon.Olustur(MenuIkon.Hayvan, Tema.Yesil);
        ClientSize = new Size(760, yukseklik);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;

        _alanlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, AutoScroll = false, Padding = new Padding(40, 28, 40, 20) };
        _alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        SatirEkle(Etiket(baslik, 18f, Tema.Yazi, semibold: true), 44);
        SatirEkle(Etiket(aciklama, 9.5f, Tema.SilikYazi), 44);
        AlanlariOlustur();

        var buton = new SimpleButton { Text = butonMetni, Dock = DockStyle.Fill, Margin = new Padding(3, 14, 3, 3) };
        buton.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        Tema.AnaButon(buton);
        buton.Click += (_, _) => Onayla();
        SatirEkle(buton, 58);
        AltAlaniOlustur();
        AcceptButton = buton;

        Controls.Add(_alanlar);
        Controls.Add(SolPanel());
    }

    protected abstract void AlanlariOlustur();

    /// <summary>Butonun altına bağlantı eklemek isteyen formlar için.</summary>
    protected virtual void AltAlaniOlustur() { }

    protected void BaglantiEkle(string metin, Action tiklandi)
    {
        var baglanti = new HyperlinkLabelControl { Text = metin, Anchor = AnchorStyles.None };
        baglanti.Appearance.Font = new Font("Segoe UI", 10f);
        baglanti.Click += (_, _) => tiklandi();
        SatirEkle(baglanti, 36);
    }

    /// <summary>Girişi veya kaydı yapar, oturumu açılacak kullanıcıyı döndürür.</summary>
    protected abstract Kullanici KullaniciyiBelirle();

    protected TextEdit AlanEkle(string baslik, bool sifre = false)
    {
        SatirEkle(Etiket(baslik, 9.5f, Tema.Yazi), 26);
        var editor = new TextEdit { Dock = DockStyle.Fill };
        editor.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        editor.Properties.UseSystemPasswordChar = sifre;
        SatirEkle(editor, 46);
        return editor;
    }

    private void Onayla()
    {
        UseWaitCursor = true;
        try
        {
            var kullanici = KullaniciyiBelirle();
            if (string.IsNullOrEmpty(kullanici.KurtarmaOzeti))
            {
                using var kodFormu = new KurtarmaKoduFormu(new KullaniciServisi().KurtarmaKoduOlustur(kullanici.Id));
                kodFormu.ShowDialog(this);
            }
            Oturum.Baslat(kullanici);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
        finally { UseWaitCursor = false; }
    }

    private void SatirEkle(Control kontrol, int yukseklik)
    {
        _alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        _alanlar.Controls.Add(kontrol, 0, _alanlar.RowStyles.Count - 1);
        _alanlar.RowCount = _alanlar.RowStyles.Count + 1; // son satır kalan boşluğu alır
    }

    private static LabelControl Etiket(string metin, float punto, Color renk, bool semibold = false)
    {
        var etiket = new LabelControl { Text = metin, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
        etiket.Appearance.Font = new Font(semibold ? "Segoe UI Semibold" : "Segoe UI", punto);
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        return etiket;
    }

    private static PanelControl SolPanel()
    {
        var panel = new PanelControl { Dock = DockStyle.Left, Width = 290, BorderStyle = BorderStyles.NoBorder };
        panel.Appearance.BackColor = Tema.MenuZemin;
        panel.Appearance.Options.UseBackColor = true;
        var logo = new LabelControl
        {
            Text = "Akıllı Çiftlik\nYönetim ve\nCanlı Hayvan Pazarı", Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None,
            ImageAlignToText = ImageAlignToText.TopCenter, IndentBetweenImageAndText = 16
        };
        logo.Appearance.Font = new Font("Segoe UI Semibold", 12f);
        logo.Appearance.ForeColor = Color.White;
        logo.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        logo.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        logo.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        logo.ImageOptions.SvgImage = MenuIkon.Olustur(MenuIkon.Hayvan, Color.White);
        logo.ImageOptions.SvgImageSize = new Size(96, 96);
        logo.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
        panel.Controls.Add(logo);
        return panel;
    }
}

public class GirisFormu() : GirisFormuBase("Hoş geldiniz", "Devam etmek için giriş yapın.", "Giriş Yap", 400)
{
    private TextEdit _kullaniciAdi = null!, _sifre = null!;

    protected override void AlanlariOlustur()
    {
        _kullaniciAdi = AlanEkle("Kullanıcı adı");
        _sifre = AlanEkle("Şifre", sifre: true);
    }

    protected override void AltAlaniOlustur() => BaglantiEkle("Şifremi unuttum", () =>
    {
        using var form = new SifremiUnuttumFormu(_kullaniciAdi.Text);
        if (form.ShowDialog(this) == DialogResult.OK) DialogResult = DialogResult.OK; // oturum orada açıldı
    });

    protected override Kullanici KullaniciyiBelirle()
    {
        try { return new KullaniciServisi().GirisYap(_kullaniciAdi.Text, _sifre.Text); }
        catch
        {
            _sifre.Text = "";
            _sifre.Focus();
            throw;
        }
    }
}

/// <summary>Kurtarma koduyla yeni şifre belirler ve oturumu açar.</summary>
public class SifremiUnuttumFormu : GirisFormuBase
{
    private TextEdit _kullaniciAdi = null!, _kod = null!, _sifre = null!, _sifreTekrar = null!;

    public SifremiUnuttumFormu(string kullaniciAdi) : base("Şifremi unuttum",
        "Kodunuz yoksa yöneticinizden yeni şifre isteyin.", "Şifreyi Değiştir", 550) =>
        _kullaniciAdi.Text = kullaniciAdi;

    protected override void AlanlariOlustur()
    {
        _kullaniciAdi = AlanEkle("Kullanıcı adı");
        _kod = AlanEkle("Kurtarma kodu (XXXX-XXXX-XXXX)");
        _sifre = AlanEkle($"Yeni şifre (en az {KullaniciServisi.EnAzSifreUzunlugu} karakter)", sifre: true);
        _sifreTekrar = AlanEkle("Yeni şifre (tekrar)", sifre: true);
    }

    protected override Kullanici KullaniciyiBelirle()
    {
        if (_sifre.Text != _sifreTekrar.Text)
            throw new Business.Exceptions.IsKuraliException("Girdiğiniz iki şifre aynı değil.");
        return new KullaniciServisi().SifreSifirla(_kullaniciAdi.Text, _kod.Text, _sifre.Text);
    }
}

/// <summary>Yeni üretilen kurtarma kodunu bir kez gösterir.</summary>
public class KurtarmaKoduFormu : XtraForm
{
    public KurtarmaKoduFormu(string kod)
    {
        Text = "Kurtarma kodunuz";
        ClientSize = new Size(500, 250);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;

        var aciklama = new LabelControl
        {
            Text = "Şifrenizi unutursanız bu kodla yeni şifre belirleyebilirsiniz.\nKodu bir yere not edin; tekrar gösterilmeyecek.",
            Bounds = new Rectangle(28, 22, 444, 54), AutoSizeMode = LabelAutoSizeMode.None
        };
        aciklama.Appearance.Font = new Font("Segoe UI", 10f);
        aciklama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var kutu = new TextEdit { Text = kod, Bounds = new Rectangle(28, 90, 444, 60) };
        kutu.Properties.ReadOnly = true;
        kutu.Properties.Appearance.Font = new Font("Consolas", 20f, FontStyle.Bold);
        kutu.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

        var kopyala = new SimpleButton { Text = "Kopyala", Bounds = new Rectangle(28, 180, 130, 42) };
        kopyala.Click += (_, _) =>
        {
            try { Clipboard.SetText(kod); kopyala.Text = "Kopyalandı"; }
            catch (Exception ex) { Mesaj.Hata(ex); }
        };
        var tamam = new SimpleButton { Text = "Not aldım, devam et", Bounds = new Rectangle(272, 180, 200, 42), DialogResult = DialogResult.OK };
        Tema.AnaButon(tamam);
        Controls.AddRange([aciklama, kutu, kopyala, tamam]);
        ActiveControl = kopyala; // Enter'a basılı kalınca pencere kod okunmadan kapanmasın
    }
}

/// <summary>Uygulama ilk kez açıldığında yönetici hesabını oluşturur; kodda hazır şifre bulunmaz.</summary>
public class IlkKurulumFormu() : GirisFormuBase("Yönetici hesabı oluşturun",
    "Diğer kullanıcıları bu hesapla ekleyeceksiniz.", "Hesabı Oluştur", 550)
{
    private TextEdit _adSoyad = null!, _kullaniciAdi = null!, _sifre = null!, _sifreTekrar = null!;

    protected override void AlanlariOlustur()
    {
        _adSoyad = AlanEkle("Ad soyad");
        _kullaniciAdi = AlanEkle("Kullanıcı adı (Türkçe karakter ve boşluk olmadan)");
        _sifre = AlanEkle($"Şifre (en az {KullaniciServisi.EnAzSifreUzunlugu} karakter)", sifre: true);
        _sifreTekrar = AlanEkle("Şifre (tekrar)", sifre: true);
    }

    protected override Kullanici KullaniciyiBelirle()
    {
        if (_sifre.Text != _sifreTekrar.Text)
            throw new Business.Exceptions.IsKuraliException("Girdiğiniz iki şifre aynı değil.");
        var yonetici = new Kullanici { AdSoyad = _adSoyad.Text.Trim(), KullaniciAdi = _kullaniciAdi.Text, Rol = KullaniciRolu.Yonetici };
        new KullaniciServisi().Kaydet(yonetici, _sifre.Text);
        return yonetici;
    }
}
