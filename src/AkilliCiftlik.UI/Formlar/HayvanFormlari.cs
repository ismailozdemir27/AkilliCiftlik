using AkilliCiftlik.Business.Degerleme;
using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using AkilliCiftlik.UI.Raporlar;
using DevExpress.Data;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class HayvanListeFormu : ListeFormuBase
{
    private readonly HayvanServisi _servis = new();

    public HayvanListeFormu() : base("Hayvanlar", Modul.Hayvanlar)
    {
        // Tahmini değer veritabanında tutulmaz; her satır için çok biçimli hesaplayıcı ile hesaplanır.
        Gorunum.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == "TahminiDeger" && e.IsGetData && e.Row is Hayvan h)
                e.Value = DegerHesaplayiciFabrikasi.TahminiDeger(h);
        };
        ButonEkle("Kimlik Kartı", Ikon.Belge, () => BelgeGoster(id =>
            new HayvanKimlikKarti(_servis.Getir(id)!, new SaglikKaydiServisi().HayvaninKayitlari(id)))).Width = 145;
    }

    protected override object VeriGetir() => _servis.Listele();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(Hayvan.IrkId), nameof(Hayvan.CiftlikId), nameof(Hayvan.Irk), nameof(Hayvan.Ciftlik),
              nameof(Hayvan.SaglikKayitlari), nameof(Hayvan.SutKayitlari), nameof(Hayvan.Ilanlar), nameof(Hayvan.Notlar));

        Baslik(nameof(Hayvan.KupeNo), "Küpe No");
        Baslik(nameof(Hayvan.Ad), "Adı");
        Baslik(nameof(Hayvan.DogumTarihi), "Doğum Tarihi");
        Baslik(nameof(Hayvan.Agirlik), "Ağırlık (kg)");
        Baslik(nameof(Hayvan.YasAy), "Yaş (ay)");
        EnumSutunu<Cinsiyet>(nameof(Hayvan.Cinsiyet));
        EnumSutunu<HayvanDurumu>(nameof(Hayvan.Durum));

        IliskiliSutunEkle("Irk.Tur.Ad", "Tür", 2);
        IliskiliSutunEkle("Irk.Ad", "Irk", 3);
        IliskiliSutunEkle("Ciftlik.Ad", "Çiftlik", 4);

        if (Sutun(nameof(Hayvan.KupeNo)) is { } kupe)
            kupe.Summary.Add(SummaryItemType.Count, nameof(Hayvan.KupeNo), "{0} hayvan");

        var deger = Gorunum.Columns.AddVisible("TahminiDeger", "Tahmini Değer");
        deger.UnboundDataType = typeof(decimal);
        deger.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        deger.DisplayFormat.FormatString = "c0";
        deger.Summary.Add(SummaryItemType.Sum, "TahminiDeger", "Toplam: {0:c0}");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new HayvanDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class HayvanDuzenleFormu(int? id) : DuzenleFormuBase("Hayvan", id)
{
    private readonly HayvanServisi _servis = new();
    private TextEdit _kupeNo = null!, _ad = null!;
    private LookUpEdit _irk = null!, _ciftlik = null!;
    private ImageComboBoxEdit _cinsiyet = null!, _durum = null!;
    private DateEdit _dogumTarihi = null!;
    private SpinEdit _agirlik = null!;
    private MemoEdit _notlar = null!;
    private LabelControl _tahminiDeger = null!;

    protected override void AlanlariOlustur()
    {
        _kupeNo = Alan("Küpe No", new TextEdit());
        _kupeNo.Properties.CharacterCasing = CharacterCasing.Upper;
        _kupeNo.Properties.MaxLength = 14;
        _kupeNo.Properties.NullValuePrompt = "TR270000000001";

        _ad = Alan("Adı", new TextEdit());
        _irk = Alan("Irk", new LookUpEdit());
        _irk.Bagla(new TurServisi().IrklariListele(), "Irk");
        _ciftlik = Alan("Çiftlik", new LookUpEdit());
        _ciftlik.Bagla(new CiftlikServisi().Listele(), "Çiftlik");
        _cinsiyet = Alan("Cinsiyet", EditorYardimcisi.EnumEditor<Cinsiyet>());
        _dogumTarihi = Alan("Doğum Tarihi", new DateEdit());
        _dogumTarihi.Properties.MaxValue = DateTime.Today;
        _agirlik = Alan("Ağırlık (kg)", EditorYardimcisi.SayiEditor(0, 2000));
        _durum = Alan("Durum", EditorYardimcisi.EnumEditor<HayvanDurumu>());
        _notlar = UzunAlan("Notlar");
        _tahminiDeger = Alan("Tahmini Değer", new LabelControl());

        // Yeni kayıt varsayılanları
        _cinsiyet.EditValue = Cinsiyet.Disi;
        _durum.EditValue = HayvanDurumu.Aktif;
        _dogumTarihi.DateTime = DateTime.Today.AddYears(-1);
        if (_ciftlik.Properties.DataSource is List<Ciftlik> { Count: 1 } tek)
            _ciftlik.EditValue = tek[0].Id;

        // Irk, ağırlık, yaş, cinsiyet değiştikçe tahmini değer anında yeniden hesaplanır.
        _irk.EditValueChanged += (_, _) => DegeriGuncelle();
        _agirlik.EditValueChanged += (_, _) => DegeriGuncelle();
        _dogumTarihi.EditValueChanged += (_, _) => DegeriGuncelle();
        _cinsiyet.EditValueChanged += (_, _) => DegeriGuncelle();
        DegeriGuncelle();
    }

    protected override void KaydiYukle(int id)
    {
        var h = _servis.Getir(id) ?? throw new InvalidOperationException("Hayvan bulunamadı.");
        _kupeNo.Text = h.KupeNo;
        _ad.Text = h.Ad;
        _irk.EditValue = h.IrkId;
        _ciftlik.EditValue = h.CiftlikId;
        _cinsiyet.EditValue = h.Cinsiyet;
        _dogumTarihi.DateTime = h.DogumTarihi;
        _agirlik.Value = h.Agirlik;
        _durum.EditValue = h.Durum;
        _notlar.Text = h.Notlar;
    }

    private Hayvan FormdanOku() => new()
    {
        Id = KayitId ?? 0,
        KupeNo = _kupeNo.Text.Trim(),
        Ad = _ad.BosIseNull(),
        IrkId = _irk.EditValue as int? ?? 0,
        CiftlikId = _ciftlik.EditValue as int? ?? 0,
        Cinsiyet = _cinsiyet.EditValue as Cinsiyet? ?? Cinsiyet.Disi,
        DogumTarihi = _dogumTarihi.DateTime.Date,
        Agirlik = _agirlik.Value,
        Durum = _durum.EditValue as HayvanDurumu? ?? HayvanDurumu.Aktif,
        Notlar = _notlar.BosIseNull()
    };

    protected override void Kaydet() => _servis.Kaydet(FormdanOku());

    private void DegeriGuncelle()
    {
        if (_irk.GetSelectedDataRow() is not Irk irk || _agirlik.Value <= 0)
        {
            _tahminiDeger.Text = "-";
            return;
        }
        var h = FormdanOku();
        h.Irk = irk;
        _tahminiDeger.Text = $"{DegerHesaplayiciFabrikasi.TahminiDeger(h):c0}  ({irk.Tur?.Kategori.Aciklama()})";
    }
}
