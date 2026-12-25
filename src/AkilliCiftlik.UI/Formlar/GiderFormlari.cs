using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliCiftlik.UI.Formlar;

public class GiderListeFormu() : ListeFormuBase("Giderler", Modul.Giderler)
{
    private readonly GiderServisi _servis = new();

    protected override object VeriGetir() => _servis.Listele().OrderByDescending(x => x.Tarih).ToList();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(Gider.CiftlikId), nameof(Gider.Ciftlik), nameof(Gider.HayvanId), nameof(Gider.Hayvan));
        IliskiliSutunEkle("Ciftlik.Ad", "Çiftlik", 0);
        IliskiliSutunEkle("Hayvan.GorunenAd", "Hayvan", 1);
        Baslik(nameof(Gider.Tur), "Gider Türü");
        Baslik(nameof(Gider.Aciklama), "Açıklama");
        EnumSutunu<GiderTuru>(nameof(Gider.Tur));
        ParaSutunu(nameof(Gider.Tutar));
        Sutun(nameof(Gider.Tutar))?.Summary.Add(SummaryItemType.Sum, nameof(Gider.Tutar), "Toplam: {0:c0}");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new GiderDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class GiderDuzenleFormu(int? id) : DuzenleFormuBase("Gider", id)
{
    private readonly GiderServisi _servis = new();
    private LookUpEdit _ciftlik = null!, _hayvan = null!;
    private ImageComboBoxEdit _tur = null!;
    private DateEdit _tarih = null!;
    private SpinEdit _tutar = null!;
    private TextEdit _aciklama = null!;
    private List<Hayvan> _hayvanlar = new();

    protected override void AlanlariOlustur()
    {
        _hayvanlar = new HayvanServisi().Listele();
        _ciftlik = Alan("Çiftlik", new LookUpEdit());
        _ciftlik.Bagla(new CiftlikServisi().Listele(), "Çiftlik");
        _hayvan = Alan("Hayvan (isteğe bağlı)", new LookUpEdit());
        // Seçilen çiftliğin hayvanları listelenir; boş bırakılan gider çiftliğin geneline yazılır.
        _ciftlik.EditValueChanged += (_, _) => { _hayvan.EditValue = null; HayvanlariDoldur(); };
        var temizle = new EditorButton(ButtonPredefines.Clear);
        _hayvan.Properties.Buttons.Add(temizle);
        _hayvan.ButtonClick += (_, e) => { if (e.Button == temizle) _hayvan.EditValue = null; };
        HayvanlariDoldur();
        _tur = Alan("Gider Türü", EditorYardimcisi.EnumEditor<GiderTuru>());
        _tur.EditValue = GiderTuru.Yem;
        _tarih = Alan("Tarih", new DateEdit());
        _tarih.DateTime = DateTime.Today;
        _tarih.Properties.MaxValue = DateTime.Today;
        _tutar = Alan("Tutar (₺)", EditorYardimcisi.SayiEditor(0, 10_000_000));
        _aciklama = Alan("Açıklama", new TextEdit());
        _aciklama.Properties.NullValuePrompt = "Veteriner masraflarını Sağlık Kayıtları'na girin";
    }

    private void HayvanlariDoldur()
    {
        var ciftlikId = _ciftlik.EditValue as int? ?? 0;
        _hayvan.Bagla(_hayvanlar.Where(h => h.CiftlikId == ciftlikId), "Hayvan");
        _hayvan.Properties.NullText = "(Çiftliğin geneli)";
    }

    protected override void KaydiYukle(int id)
    {
        var g = _servis.Getir(id) ?? throw new InvalidOperationException("Gider bulunamadı.");
        _ciftlik.EditValue = g.CiftlikId;
        _hayvan.EditValue = g.HayvanId;
        _tur.EditValue = g.Tur;
        _tarih.DateTime = g.Tarih;
        _tutar.Value = g.Tutar;
        _aciklama.Text = g.Aciklama;
    }

    protected override void Kaydet() => _servis.Kaydet(new Gider
    {
        Id = KayitId ?? 0,
        CiftlikId = _ciftlik.EditValue as int? ?? 0,
        HayvanId = _hayvan.EditValue as int?,
        Tur = _tur.EditValue as GiderTuru? ?? GiderTuru.Diger,
        Tarih = _tarih.DateTime.Date,
        Tutar = _tutar.Value,
        Aciklama = _aciklama.BosIseNull()
    });
}
