using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class MusteriListeFormu() : ListeFormuBase("Müşteriler", Modul.Musteriler)
{
    private readonly MusteriServisi _servis = new();

    protected override object VeriGetir() => _servis.Listele();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(Musteri.Satislar));
        Baslik(nameof(Musteri.AdSoyad), "Ad Soyad");
        Baslik(nameof(Musteri.Eposta), "E-posta");
        Baslik(nameof(Musteri.Il), "İl");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new MusteriDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class MusteriDuzenleFormu(int? id) : DuzenleFormuBase("Müşteri", id)
{
    private readonly MusteriServisi _servis = new();
    private TextEdit _adSoyad = null!, _telefon = null!, _eposta = null!, _il = null!;

    protected override void AlanlariOlustur()
    {
        _adSoyad = Alan("Ad Soyad", new TextEdit());
        _telefon = Alan("Telefon", new TextEdit());
        _telefon.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.SimpleMaskManager));
        _telefon.Properties.MaskSettings.Set("mask", "0000 000 00 00");
        _eposta = Alan("E-posta", new TextEdit());
        _il = Alan("İl", new TextEdit());
    }

    protected override void KaydiYukle(int id)
    {
        var m = _servis.Getir(id) ?? throw new InvalidOperationException("Müşteri bulunamadı.");
        _adSoyad.Text = m.AdSoyad;
        _telefon.Text = m.Telefon;
        _eposta.Text = m.Eposta;
        _il.Text = m.Il;
    }

    protected override void Kaydet() => _servis.Kaydet(new Musteri
    {
        Id = KayitId ?? 0,
        AdSoyad = _adSoyad.Text.Trim(),
        Telefon = _telefon.Text.Trim(),
        Eposta = _eposta.BosIseNull(),
        Il = _il.BosIseNull()
    });
}
