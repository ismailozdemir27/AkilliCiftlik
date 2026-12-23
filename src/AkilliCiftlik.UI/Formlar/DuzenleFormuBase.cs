using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace AkilliCiftlik.UI.Formlar;

/// <summary>
/// Tüm ekleme/düzenleme pencerelerinin ortak atası.
/// Alanlar LayoutControl ile otomatik hizalanır; Kaydet/İptal ve hata yönetimi ortaktır.
/// </summary>
public abstract class DuzenleFormuBase : XtraForm
{
    protected LayoutControl Yerlesim { get; }
    protected int? KayitId { get; }
    protected bool YeniKayit => KayitId is null;

    protected DuzenleFormuBase(string varlikAdi, int? kayitId)
    {
        KayitId = kayitId;
        Text = YeniKayit ? $"Yeni {varlikAdi}" : $"{varlikAdi} Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Size = new Size(520, 480);

        Yerlesim = new LayoutControl { Dock = DockStyle.Fill };
        Controls.Add(Yerlesim);

        var butonPaneli = new PanelControl { Dock = DockStyle.Bottom, Height = 48 };
        var kaydet = new SimpleButton { Text = "Kaydet", Width = 110, Dock = DockStyle.Right };
        kaydet.ImageOptions.SvgImage = Ikon.Kaydet;
        kaydet.ImageOptions.SvgImageSize = new Size(18, 18);
        var iptal = new SimpleButton { Text = "İptal", Width = 110, Dock = DockStyle.Right, DialogResult = DialogResult.Cancel };
        iptal.ImageOptions.SvgImage = Ikon.Iptal;
        iptal.ImageOptions.SvgImageSize = new Size(18, 18);
        butonPaneli.Padding = new Padding(6);
        butonPaneli.Controls.Add(kaydet);
        butonPaneli.Controls.Add(iptal);
        Controls.Add(butonPaneli);

        AcceptButton = kaydet;
        CancelButton = iptal;
        kaydet.Click += (_, _) => KaydetTiklandi();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            Yerlesim.BeginUpdate();
            AlanlariOlustur();
            if (!YeniKayit) KaydiYukle(KayitId!.Value);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
            Close();
        }
        finally
        {
            Yerlesim.EndUpdate();
        }
    }

    /// <summary>Editörleri oluşturup Alan() ile forma ekler.</summary>
    protected abstract void AlanlariOlustur();

    /// <summary>Mevcut kaydı veritabanından okuyup editörlere doldurur.</summary>
    protected abstract void KaydiYukle(int id);

    /// <summary>Editörlerden varlık oluşturup servise kaydettirir.</summary>
    protected abstract void Kaydet();

    protected T Alan<T>(string baslik, T editor) where T : Control
    {
        editor.Name = "edt" + baslik.Replace(" ", "");
        var oge = Yerlesim.AddItem(baslik, editor);
        oge.TextLocation = DevExpress.Utils.Locations.Left;
        return editor;
    }

    /// <summary>Çok satırlı alanlar için (ör. notlar) yükseklik ayarlı ekleme.</summary>
    protected MemoEdit UzunAlan(string baslik, int yukseklik = 80)
    {
        var editor = Alan(baslik, new MemoEdit());
        var oge = Yerlesim.GetItemByControl(editor);
        oge.SizeConstraintsType = SizeConstraintsType.Custom;
        oge.MinSize = new Size(100, yukseklik);
        oge.MaxSize = new Size(0, yukseklik);
        return editor;
    }

    /// <summary>Alanların arasına (ör. "Yapay zeka ile yaz") bir buton ekler.</summary>
    protected SimpleButton ButonAlani(string metin, DevExpress.Utils.Svg.SvgImage? ikon, Func<Task> tiklandi)
    {
        var buton = new SimpleButton { Text = metin };
        buton.ImageOptions.SvgImage = ikon;
        buton.ImageOptions.SvgImageSize = new Size(18, 18);
        buton.Click += async (_, _) => await GuvenliAsync(tiklandi);
        var oge = Yerlesim.AddItem("", buton);
        oge.TextVisible = false;
        return buton;
    }

    protected SimpleButton ButonAlani(string metin, DevExpress.Utils.Svg.SvgImage? ikon, Action tiklandi) =>
        ButonAlani(metin, ikon, () => { tiklandi(); return Task.CompletedTask; });

    /// <summary>Uzun işlemlerde form üzerinde bekleme animasyonu gösterir ve hataları yakalar.</summary>
    protected async Task GuvenliAsync(Func<Task> islem)
    {
        var bekleme = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(this);
        try { await islem(); }
        catch (Exception ex) { Mesaj.Hata(ex); }
        finally { DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(bekleme); }
    }

    private void KaydetTiklandi()
    {
        try
        {
            Kaydet();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (OperationCanceledException)
        {
            // Kullanıcı onay sorusuna "Hayır" dedi; form açık kalır.
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }
}
