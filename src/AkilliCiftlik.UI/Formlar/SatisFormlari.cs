using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using AkilliCiftlik.UI.Raporlar;
using DevExpress.Data;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class SatisListeFormu : ListeFormuBase
{
    private readonly SatisServisi _servis = new();

    public SatisListeFormu() : base("Satışlar", Modul.Satislar) =>
        ButonEkle("Sözleşme", Ikon.Belge, () => BelgeGoster(id => new SatisSozlesmesi(_servis.Getir(id)!)));

    protected override object VeriGetir() => _servis.Listele().OrderByDescending(x => x.SatisTarihi).ToList();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(Satis.IlanId), nameof(Satis.Ilan), nameof(Satis.MusteriId), nameof(Satis.Musteri));
        IliskiliSutunEkle("Ilan.Baslik", "İlan", 0);
        IliskiliSutunEkle("Ilan.Hayvan.KupeNo", "Küpe No", 1);
        IliskiliSutunEkle("Musteri.AdSoyad", "Alıcı", 2);
        Baslik(nameof(Satis.SatisTarihi), "Satış Tarihi");
        Baslik(nameof(Satis.SatisFiyati), "Satış Fiyatı");
        Baslik(nameof(Satis.OdemeTuru), "Ödeme");
        EnumSutunu<OdemeTuru>(nameof(Satis.OdemeTuru));
        ParaSutunu(nameof(Satis.SatisFiyati));
        Sutun(nameof(Satis.SatisFiyati))?.Summary.Add(SummaryItemType.Sum, nameof(Satis.SatisFiyati), "Ciro: {0:c0}");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new SatisDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class SatisDuzenleFormu(int? id) : DuzenleFormuBase("Satış", id)
{
    private readonly SatisServisi _servis = new();
    private LookUpEdit _ilan = null!, _musteri = null!;
    private DateEdit _tarih = null!;
    private SpinEdit _fiyat = null!;
    private ImageComboBoxEdit _odeme = null!;
    private List<Ilan> _ilanlar = new();

    protected override void AlanlariOlustur()
    {
        Size = new Size(540, 320);
        _ilan = Alan("İlan", new LookUpEdit());
        _ilanlar = new IlanServisi().AktifIlanlar();
        _ilan.Bagla(_ilanlar, "İlan");
        _ilan.EditValueChanged += (_, _) =>
        {
            // İlan seçilince satış fiyatı ilan fiyatıyla doldurulur (pazarlıkla değiştirilebilir).
            if (YeniKayit && _ilan.EditValue is int iid && _ilanlar.FirstOrDefault(i => i.Id == iid) is { } ilan)
                _fiyat.Value = ilan.Fiyat;
        };
        _musteri = Alan("Alıcı (Müşteri)", new LookUpEdit());
        _musteri.Bagla(new MusteriServisi().Listele(), "Müşteri");
        _tarih = Alan("Satış Tarihi", new DateEdit());
        _tarih.DateTime = DateTime.Today;
        _fiyat = Alan("Satış Fiyatı (₺)", EditorYardimcisi.SayiEditor(0, 10_000_000, "c0"));
        _odeme = Alan("Ödeme Türü", EditorYardimcisi.EnumEditor<OdemeTuru>());
        _odeme.EditValue = OdemeTuru.Nakit;

        if (YeniKayit && _ilanlar.Count == 0)
            Mesaj.Bilgi("Satışa hazır aktif ilan yok. Önce 'Pazar İlanları' ekranından ilan oluşturun.");
    }

    protected override void KaydiYukle(int id)
    {
        var s = _servis.Getir(id) ?? throw new InvalidOperationException("Satış bulunamadı.");
        var ilan = new IlanServisi().Getir(s.IlanId);
        if (ilan is not null && _ilanlar.All(i => i.Id != ilan.Id))
        {
            _ilanlar.Add(ilan);
            _ilan.Bagla(_ilanlar, "İlan");
        }
        _ilan.EditValue = s.IlanId;
        _ilan.Enabled = false;
        _musteri.EditValue = s.MusteriId;
        _tarih.DateTime = s.SatisTarihi;
        _fiyat.Value = s.SatisFiyati;
        _odeme.EditValue = s.OdemeTuru;
    }

    protected override void Kaydet()
    {
        if (YeniKayit && !Mesaj.Onay("Satış kaydedildiğinde ilan ve hayvan 'Satıldı' olarak işaretlenecek ve satış silinemeyecek. Devam edilsin mi?"))
            throw new OperationCanceledException();
        _servis.Kaydet(new Satis
        {
            Id = KayitId ?? 0,
            IlanId = _ilan.EditValue as int? ?? 0,
            MusteriId = _musteri.EditValue as int? ?? 0,
            SatisTarihi = _tarih.DateTime.Date,
            SatisFiyati = _fiyat.Value,
            OdemeTuru = _odeme.EditValue as OdemeTuru? ?? OdemeTuru.Nakit
        });
    }
}
