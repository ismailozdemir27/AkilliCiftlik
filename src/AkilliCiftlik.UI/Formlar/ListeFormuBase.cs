using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliCiftlik.UI.Formlar;

/// <summary>
/// Tüm liste ekranlarının ortak atası (soyut sınıf).
/// Izgara, araç çubuğu, arama, Excel'e aktarma ve hata yönetimi burada bir kez yazılır;
/// alt sınıflar yalnızca veri kaynağını ve düzenleme formunu belirtir.
/// </summary>
public abstract class ListeFormuBase : XtraForm
{
    protected GridControl Izgara { get; }
    protected GridView Gorunum { get; }
    protected PanelControl AracCubugu { get; }

    protected ListeFormuBase(string baslik)
    {
        Text = baslik;
        Size = new Size(1000, 600);

        Izgara = new GridControl { Dock = DockStyle.Fill };
        Gorunum = new GridView(Izgara);
        Izgara.MainView = Gorunum;
        Izgara.ViewCollection.Add(Gorunum);

        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.ShowFindButton = false; // yazdıkça arar
        Gorunum.OptionsDetail.EnableMasterViewMode = false;
        Gorunum.OptionsFind.FindNullPrompt = "Aramak için yazın...";
        Gorunum.OptionsView.ShowGroupPanel = true;
        Gorunum.OptionsView.ShowFooter = true;
        Gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        Gorunum.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
        Gorunum.DoubleClick += (_, _) => DuzenleTiklandi();
        Gorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete) SilTiklandi();
            if (e.KeyCode == Keys.Enter) DuzenleTiklandi();
        };

        AracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 44 };
        AracCubugu.Padding = new Padding(4);

        Controls.Add(Izgara);
        Controls.Add(AracCubugu);

        ButonEkle("Yeni", Ikon.Ekle, YeniTiklandi);
        ButonEkle("Düzenle", Ikon.Duzenle, DuzenleTiklandi);
        ButonEkle("Sil", Ikon.Sil, SilTiklandi);
        ButonEkle("Yenile", Ikon.Yenile, Yenile);
        ButonEkle("Excel'e Aktar", Ikon.Excel, ExceleAktar);
        ButonEkle("Yazdır", Ikon.Yazdir, () => Izgara.ShowRibbonPrintPreview());
    }

    // ---------- Alt sınıfların doldurması gerekenler ----------

    /// <summary>Izgarada gösterilecek kayıtlar.</summary>
    protected abstract object VeriGetir();

    /// <summary>Düzenleme formunu açar. id null ise yeni kayıt. Kaydedildiyse true döner.</summary>
    protected abstract bool DuzenlemeFormuAc(int? id);

    protected abstract void KayitSil(int id);

    /// <summary>Sütun başlıkları, gizlenecek alanlar vb. (isteğe bağlı ezilir).</summary>
    protected virtual void SutunlariDuzenle() { }

    // ---------- Ortak davranış ----------

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
        if (Gorunum.Columns.Count == 0)
            Gorunum.PopulateColumns(); // veri kaynağındaki özelliklerden sütunları oluştur
        SutunlariDuzenle();
        Gorunum.BestFitColumns();
    }

    protected SimpleButton ButonEkle(string metin, DevExpress.Utils.Svg.SvgImage? ikon, Action tiklandi)
    {
        var buton = new SimpleButton
        {
            Text = metin,
            Dock = DockStyle.Left,
            Width = 120,
            Margin = new Padding(2)
        };
        buton.ImageOptions.SvgImage = ikon;
        buton.ImageOptions.SvgImageSize = new Size(20, 20);
        buton.Click += (_, _) => Guvenli(tiklandi);
        AracCubugu.Controls.Add(buton);
        buton.BringToFront(); // eklenme sırasına göre soldan sağa diz
        return buton;
    }

    protected void Yenile()
    {
        Guvenli(() =>
        {
            int odak = Gorunum.FocusedRowHandle;
            Izgara.DataSource = VeriGetir();
            if (odak >= 0 && odak < Gorunum.RowCount) Gorunum.FocusedRowHandle = odak;
        });
    }

    protected BaseEntity? SeciliKayit => Gorunum.GetFocusedRow() as BaseEntity;

    private void YeniTiklandi()
    {
        if (DuzenlemeFormuAc(null)) Yenile();
    }

    private void DuzenleTiklandi()
    {
        if (SeciliKayit is not { } kayit)
        {
            Mesaj.Uyari("Lütfen listeden bir kayıt seçin.");
            return;
        }
        Guvenli(() => { if (DuzenlemeFormuAc(kayit.Id)) Yenile(); });
    }

    private void SilTiklandi()
    {
        if (SeciliKayit is not { } kayit)
        {
            Mesaj.Uyari("Lütfen silinecek kaydı seçin.");
            return;
        }
        if (!Mesaj.Onay($"'{kayit.GorunenAd}' kaydı silinsin mi?")) return;
        Guvenli(() =>
        {
            KayitSil(kayit.Id);
            Yenile();
        });
    }

    private void ExceleAktar()
    {
        using var dialog = new XtraSaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"{Text}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        Izgara.ExportToXlsx(dialog.FileName);
        if (Mesaj.Onay("Dosya kaydedildi. Şimdi açılsın mı?"))
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
    }

    /// <summary>Tüm kullanıcı işlemleri try/catch içinde çalışır; hata türüne göre anlamlı mesaj gösterilir.</summary>
    protected static void Guvenli(Action islem)
    {
        try { islem(); }
        catch (Exception ex) { Mesaj.Hata(ex); }
    }

    /// <summary>Yapay zeka gibi uzun süren işlemler: bekleme animasyonu gösterir, hataları yakalar.</summary>
    protected async Task GuvenliAsync(Func<Task> islem)
    {
        var bekleme = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(Izgara);
        try { await islem(); }
        catch (Exception ex) { Mesaj.Hata(ex); }
        finally { DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(bekleme); }
    }

    // ---------- Sütun yardımcıları ----------

    protected GridColumn? Sutun(string alan) => Gorunum.Columns.ColumnByFieldName(alan);

    protected void Baslik(string alan, string baslik)
    {
        if (Sutun(alan) is { } s) s.Caption = baslik;
    }

    protected void Gizle(params string[] alanlar)
    {
        foreach (var alan in alanlar)
            if (Sutun(alan) is { } s) s.Visible = false;
    }

    /// <summary>İlişkili tablodan bir alanı (ör. "Irk.Ad") sütun olarak ekler.</summary>
    protected GridColumn IliskiliSutunEkle(string alan, string baslik, int sira)
    {
        var sutun = Gorunum.Columns.AddVisible(alan, baslik);
        sutun.VisibleIndex = sira;
        return sutun;
    }

    protected void EnumSutunu<TEnum>(string alan) where TEnum : struct, Enum
    {
        if (Sutun(alan) is not { } s) return;
        var editor = new RepositoryItemImageComboBox();
        editor.EnumDoldur<TEnum>();
        Izgara.RepositoryItems.Add(editor);
        s.ColumnEdit = editor;
    }

    protected void ParaSutunu(string alan)
    {
        if (Sutun(alan) is not { } s) return;
        s.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        s.DisplayFormat.FormatString = "c0";
    }

    protected void OrtakAlanlariGizle() =>
        Gizle(nameof(BaseEntity.Id), nameof(BaseEntity.OlusturmaTarihi), nameof(BaseEntity.GuncellemeTarihi), nameof(BaseEntity.GorunenAd));
}
