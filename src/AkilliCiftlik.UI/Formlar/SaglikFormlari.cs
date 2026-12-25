using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Business.YapayZeka;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Data;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class SaglikListeFormu : ListeFormuBase
{
    private readonly SaglikKaydiServisi _servis = new();

    public SaglikListeFormu() : base("Sağlık Kayıtları", Modul.Saglik)
    {
        ButonEkle("Yapay Zeka Danışmanı", Ikon.YapayZeka, () =>
        {
            using var form = new SaglikDanismaFormu((SeciliKayit as SaglikKaydi)?.HayvanId);
            form.ShowDialog(this);
        }).Width = 215;

        // Kontrol tarihi geçmiş kayıtlar kırmızı, 7 gün içinde olanlar turuncu gösterilir.
        Gorunum.RowStyle += (_, e) =>
        {
            if (e.RowHandle < 0 || Gorunum.GetRow(e.RowHandle) is not SaglikKaydi { SonrakiKontrolTarihi: { } t }) return;
            if (t < DateTime.Today) e.Appearance.ForeColor = Color.Firebrick;
            else if (t <= DateTime.Today.AddDays(7)) e.Appearance.ForeColor = Color.DarkOrange;
        };
    }

    protected override object VeriGetir() => _servis.Listele().OrderByDescending(x => x.Tarih).ToList();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(SaglikKaydi.HayvanId), nameof(SaglikKaydi.Hayvan));
        IliskiliSutunEkle("Hayvan.KupeNo", "Küpe No", 0);
        IliskiliSutunEkle("Hayvan.Ad", "Hayvan", 1);
        Baslik(nameof(SaglikKaydi.IslemTuru), "İşlem");
        Baslik(nameof(SaglikKaydi.Aciklama), "Açıklama");
        Baslik(nameof(SaglikKaydi.SonrakiKontrolTarihi), "Sonraki Kontrol");
        EnumSutunu<SaglikIslemTuru>(nameof(SaglikKaydi.IslemTuru));
        ParaSutunu(nameof(SaglikKaydi.Maliyet));
        Sutun(nameof(SaglikKaydi.Maliyet))?.Summary.Add(SummaryItemType.Sum, nameof(SaglikKaydi.Maliyet), "Toplam: {0:c0}");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new SaglikDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class SaglikDuzenleFormu(int? id) : DuzenleFormuBase("Sağlık Kaydı", id)
{
    private readonly SaglikKaydiServisi _servis = new();
    private LookUpEdit _hayvan = null!;
    private DateEdit _tarih = null!, _sonrakiKontrol = null!;
    private ImageComboBoxEdit _islem = null!;
    private MemoEdit _aciklama = null!;
    private TextEdit _veteriner = null!;
    private SpinEdit _maliyet = null!;

    protected override void AlanlariOlustur()
    {
        _hayvan = Alan("Hayvan", new LookUpEdit());
        _hayvan.Bagla(new HayvanServisi().Listele(), "Hayvan");
        _tarih = Alan("İşlem Tarihi", new DateEdit());
        _tarih.DateTime = DateTime.Today;
        _islem = Alan("İşlem Türü", EditorYardimcisi.EnumEditor<SaglikIslemTuru>());
        _islem.EditValue = SaglikIslemTuru.Asi;
        _aciklama = UzunAlan("Açıklama");
        _veteriner = Alan("Veteriner", new TextEdit());
        _maliyet = Alan("Maliyet (₺)", EditorYardimcisi.SayiEditor(0, 1_000_000));
        _sonrakiKontrol = Alan("Sonraki Kontrol", new DateEdit());
        _sonrakiKontrol.Properties.NullText = "(Yok)";
        _sonrakiKontrol.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
    }

    protected override void KaydiYukle(int id)
    {
        var k = _servis.Getir(id) ?? throw new InvalidOperationException("Kayıt bulunamadı.");
        _hayvan.EditValue = k.HayvanId;
        _tarih.DateTime = k.Tarih;
        _islem.EditValue = k.IslemTuru;
        _aciklama.Text = k.Aciklama;
        _veteriner.Text = k.Veteriner;
        _maliyet.Value = k.Maliyet;
        _sonrakiKontrol.EditValue = k.SonrakiKontrolTarihi;
    }

    protected override void Kaydet() => _servis.Kaydet(new SaglikKaydi
    {
        Id = KayitId ?? 0,
        HayvanId = _hayvan.EditValue as int? ?? 0,
        Tarih = _tarih.DateTime.Date,
        IslemTuru = _islem.EditValue as SaglikIslemTuru? ?? SaglikIslemTuru.Muayene,
        Aciklama = _aciklama.Text.Trim(),
        Veteriner = _veteriner.BosIseNull(),
        Maliyet = _maliyet.Value,
        SonrakiKontrolTarihi = _sonrakiKontrol.EditValue is DateTime d ? d.Date : null
    });
}

/// <summary>Yapay zeka özelliği: belirtilere göre ön değerlendirme.</summary>
public class SaglikDanismaFormu : XtraForm
{
    private readonly LookUpEdit _hayvan = new();
    private readonly MemoEdit _belirtiler = new();

    public SaglikDanismaFormu(int? hayvanId)
    {
        Text = "Yapay Zeka Sağlık Danışmanı";
        Size = new Size(640, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;

        var yerlesim = new DevExpress.XtraLayout.LayoutControl { Dock = DockStyle.Fill };
        Controls.Add(yerlesim);

        var hayvanlar = new HayvanServisi().AktifHayvanlar();
        _hayvan.Bagla(hayvanlar, "Hayvan");
        _hayvan.EditValue = hayvanId;
        _belirtiler.Properties.NullValuePrompt = "Ör: 2 gündür iştahsız, ateşi var, süt verimi düştü, topallıyor...";
        var danis = new SimpleButton { Text = "Yapay Zekaya Danış" };
        danis.ImageOptions.SvgImage = Ikon.YapayZeka;
        danis.ImageOptions.SvgImageSize = new Size(20, 20);
        Tema.AnaButon(danis);
        danis.Click += async (_, _) => await Danis(hayvanlar);

        yerlesim.AddItem("Hayvan", _hayvan);
        var belirtiOgesi = yerlesim.AddItem("Belirtiler", _belirtiler);
        belirtiOgesi.TextLocation = DevExpress.Utils.Locations.Top;
        yerlesim.AddItem("", danis).TextVisible = false;
        var uyari = new LabelControl { Text = "⚠ Bu bir ön değerlendirmedir, veteriner muayenesinin yerini tutmaz." };
        uyari.Appearance.ForeColor = Color.DarkOrange;
        yerlesim.AddItem("", uyari).TextVisible = false;
    }

    private async Task Danis(List<Hayvan> hayvanlar)
    {
        if (_hayvan.EditValue is not int id || string.IsNullOrWhiteSpace(_belirtiler.Text))
        {
            Mesaj.Uyari("Lütfen hayvanı seçin ve gözlemlediğiniz belirtileri yazın.");
            return;
        }
        var bekleme = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(this);
        try
        {
            var hayvan = hayvanlar.First(h => h.Id == id);
            var asistan = new CiftlikAsistani();
            var yanit = await asistan.SaglikDanisAsync(hayvan, _belirtiler.Text, new SaglikKaydiServisi().HayvaninKayitlari(id));
            DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(bekleme);
            bekleme = null;
            SonucFormu.Goster(this, $"Sağlık Ön Değerlendirmesi - {hayvan.GorunenAd}", yanit, $"Kaynak: {asistan.SaglayiciAdi}. Kesin teşhis için veteriner hekime danışın.");
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
        finally { if (bekleme is not null) DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(bekleme); }
    }
}
