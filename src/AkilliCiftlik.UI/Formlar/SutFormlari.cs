using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Business.YapayZeka;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.Data;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class SutListeFormu : ListeFormuBase
{
    private readonly SutKaydiServisi _servis = new();

    public SutListeFormu() : base("Süt Üretimi", Modul.Sut)
    {
        ButonEkle("Yapay Zeka Verim Analizi", Ikon.YapayZeka, async () => await VerimAnalizi()).Width = 225;
    }

    protected override object VeriGetir() => _servis.Listele().OrderByDescending(x => x.Tarih).ThenBy(x => x.HayvanId).ToList();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(SutKaydi.HayvanId), nameof(SutKaydi.Hayvan));
        IliskiliSutunEkle("Hayvan.KupeNo", "Küpe No", 0);
        IliskiliSutunEkle("Hayvan.Ad", "Hayvan", 1);
        Baslik(nameof(SutKaydi.MiktarLitre), "Miktar (L)");
        Sutun(nameof(SutKaydi.MiktarLitre))?.Summary.Add(SummaryItemType.Sum, nameof(SutKaydi.MiktarLitre), "Toplam: {0:n1} L");
    }

    private async Task VerimAnalizi()
    {
        if (SeciliKayit is not SutKaydi secili)
        {
            Mesaj.Uyari("Analiz için listeden ilgili hayvanın bir süt kaydını seçin.");
            return;
        }
        string? yanit = null, kaynak = null;
        Hayvan? hayvan = null;
        await GuvenliAsync(async () =>
        {
            hayvan = new HayvanServisi().Getir(secili.HayvanId)!;
            var kayitlar = _servis.HayvaninKayitlari(hayvan.Id).TakeLast(30).ToList();
            var asistan = new CiftlikAsistani();
            kaynak = asistan.SaglayiciAdi;
            yanit = await asistan.SutVerimiAnalizEtAsync(hayvan, kayitlar, new SaglikKaydiServisi().HayvaninKayitlari(hayvan.Id));
        });
        if (yanit is not null)
            SonucFormu.Goster(this, $"Süt Verimi Analizi - {hayvan!.GorunenAd}", yanit, $"Kaynak: {kaynak}");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new SutDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class SutDuzenleFormu(int? id) : DuzenleFormuBase("Süt Kaydı", id)
{
    private readonly SutKaydiServisi _servis = new();
    private LookUpEdit _hayvan = null!;
    private DateEdit _tarih = null!;
    private SpinEdit _miktar = null!;

    protected override void AlanlariOlustur()
    {
        Size = new Size(460, 240);
        _hayvan = Alan("Hayvan", new LookUpEdit());
        // Yalnızca sağılabilir (dişi, büyükbaş/küçükbaş) hayvanlar listelenir.
        _hayvan.Bagla(new HayvanServisi().AktifHayvanlar()
            .Where(h => h.Cinsiyet == Cinsiyet.Disi && h.Irk?.Tur?.Kategori != HayvanKategorisi.Kanatli), "Hayvan");
        _tarih = Alan("Tarih", new DateEdit());
        _tarih.DateTime = DateTime.Today;
        _tarih.Properties.MaxValue = DateTime.Today;
        _miktar = Alan("Miktar (L)", EditorYardimcisi.SayiEditor(0, 80, "n1"));
    }

    protected override void KaydiYukle(int id)
    {
        var k = _servis.Getir(id) ?? throw new InvalidOperationException("Kayıt bulunamadı.");
        _hayvan.EditValue = k.HayvanId;
        _tarih.DateTime = k.Tarih;
        _miktar.Value = k.MiktarLitre;
    }

    protected override void Kaydet() => _servis.Kaydet(new SutKaydi
    {
        Id = KayitId ?? 0,
        HayvanId = _hayvan.EditValue as int? ?? 0,
        Tarih = _tarih.DateTime.Date,
        MiktarLitre = _miktar.Value
    });
}
