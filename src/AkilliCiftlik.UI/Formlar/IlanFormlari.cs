using AkilliCiftlik.Business.Degerleme;
using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Business.YapayZeka;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class IlanListeFormu() : ListeFormuBase("Pazar İlanları", Modul.Ilanlar)
{
    private readonly IlanServisi _servis = new();

    protected override object VeriGetir() => _servis.Listele().OrderByDescending(x => x.IlanTarihi).ToList();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(Ilan.HayvanId), nameof(Ilan.Hayvan), nameof(Ilan.Satis), nameof(Ilan.Aciklama));
        Baslik(nameof(Ilan.Baslik), "İlan Başlığı");
        Baslik(nameof(Ilan.IlanTarihi), "İlan Tarihi");
        IliskiliSutunEkle("Hayvan.KupeNo", "Küpe No", 1);
        IliskiliSutunEkle("Hayvan.Irk.Ad", "Irk", 2);
        IliskiliSutunEkle("Hayvan.Ciftlik.Ad", "Çiftlik", 3);
        EnumSutunu<IlanDurumu>(nameof(Ilan.Durum));
        ParaSutunu(nameof(Ilan.Fiyat));
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new IlanDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class IlanDuzenleFormu(int? id) : DuzenleFormuBase("İlan", id)
{
    private readonly IlanServisi _servis = new();
    private LookUpEdit _hayvan = null!;
    private TextEdit _baslik = null!;
    private SpinEdit _fiyat = null!;
    private DateEdit _tarih = null!;
    private ImageComboBoxEdit _durum = null!;
    private MemoEdit _aciklama = null!;
    private List<Hayvan> _hayvanlar = new();

    private Hayvan? SeciliHayvan => _hayvan.EditValue is int hid ? _hayvanlar.FirstOrDefault(h => h.Id == hid) : null;

    protected override void AlanlariOlustur()
    {
        Size = new Size(620, 560);
        _hayvan = Alan("Hayvan", new LookUpEdit());
        _hayvanlar = _servis.IlanVerilebilecekHayvanlar();
        _hayvan.Bagla(_hayvanlar, "Hayvan");
        _hayvan.EditValueChanged += (_, _) => BaslikOner();

        _baslik = Alan("İlan Başlığı", new TextEdit());
        _fiyat = Alan("Fiyat (₺)", EditorYardimcisi.SayiEditor(0, 10_000_000, "c0"));
        ButonAlani("Tahmini piyasa değerini fiyat olarak kullan", Ikon.Hesap, () =>
        {
            if (SeciliHayvan is not { } h) { Mesaj.Uyari("Önce hayvanı seçin."); return; }
            _fiyat.Value = DegerHesaplayiciFabrikasi.TahminiDeger(h);
        });
        _tarih = Alan("İlan Tarihi", new DateEdit());
        _tarih.DateTime = DateTime.Today;
        _durum = Alan("Durum", EditorYardimcisi.EnumEditor<IlanDurumu>());
        _durum.EditValue = IlanDurumu.Aktif;
        _durum.Enabled = false; // yeni ilan her zaman aktif başlar
        _aciklama = UzunAlan("Açıklama", 150);
        ButonAlani("Açıklamayı Yapay Zeka ile Yaz", Ikon.YapayZeka, AciklamaYaz);
    }

    protected override void KaydiYukle(int id)
    {
        var ilan = _servis.Getir(id) ?? throw new InvalidOperationException("İlan bulunamadı.");
        // Düzenlenen ilanın hayvanı artık "Satışta" olduğu için listeye ayrıca eklenir.
        if (ilan.Hayvan is not null && _hayvanlar.All(h => h.Id != ilan.HayvanId))
        {
            _hayvanlar.Add(ilan.Hayvan);
            _hayvan.Bagla(_hayvanlar, "Hayvan");
        }
        _hayvan.EditValue = ilan.HayvanId;
        _hayvan.Enabled = false;
        _baslik.Text = ilan.Baslik;
        _fiyat.Value = ilan.Fiyat;
        _tarih.DateTime = ilan.IlanTarihi;
        _durum.EditValue = ilan.Durum;
        _durum.Enabled = ilan.Durum != IlanDurumu.Satildi;
        _aciklama.Text = ilan.Aciklama;
    }

    private void BaslikOner()
    {
        if (SeciliHayvan is not { } h || !string.IsNullOrWhiteSpace(_baslik.Text)) return;
        _baslik.Text = $"Satılık {h.Irk?.Ad} {h.Irk?.Tur?.Ad} - {h.Agirlik:0} kg";
    }

    private async Task AciklamaYaz()
    {
        if (SeciliHayvan is not { } h)
        {
            Mesaj.Uyari("Önce ilan verilecek hayvanı seçin.");
            return;
        }
        var saglik = new SaglikKaydiServisi().HayvaninKayitlari(h.Id);
        var fiyat = _fiyat.Value > 0 ? _fiyat.Value : DegerHesaplayiciFabrikasi.TahminiDeger(h);
        _aciklama.Text = await new CiftlikAsistani().IlanAciklamasiYazAsync(h, saglik, fiyat);
    }

    protected override void Kaydet() => _servis.Kaydet(new Ilan
    {
        Id = KayitId ?? 0,
        HayvanId = _hayvan.EditValue as int? ?? 0,
        Baslik = _baslik.Text.Trim(),
        Fiyat = _fiyat.Value,
        IlanTarihi = _tarih.DateTime.Date,
        Durum = _durum.EditValue as IlanDurumu? ?? IlanDurumu.Aktif,
        Aciklama = _aciklama.BosIseNull()
    });
}
