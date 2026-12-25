using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class CiftlikListeFormu() : ListeFormuBase("Çiftlikler", Modul.Ciftlikler)
{
    private readonly CiftlikServisi _servis = new();

    protected override object VeriGetir() => _servis.Listele();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        Gizle(nameof(Ciftlik.Hayvanlar));
        Baslik(nameof(Ciftlik.Ad), "Çiftlik Adı");
        Baslik(nameof(Ciftlik.Il), "İl");
        Baslik(nameof(Ciftlik.Ilce), "İlçe");
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new CiftlikDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class CiftlikDuzenleFormu(int? id) : DuzenleFormuBase("Çiftlik", id)
{
    private readonly CiftlikServisi _servis = new();
    private TextEdit _ad = null!, _il = null!, _ilce = null!, _telefon = null!;
    private MemoEdit _adres = null!;

    protected override void AlanlariOlustur()
    {
        _ad = Alan("Çiftlik Adı", new TextEdit());
        _il = Alan("İl", new TextEdit());
        _ilce = Alan("İlçe", new TextEdit());
        _telefon = Alan("Telefon", new TextEdit());
        _telefon.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.SimpleMaskManager));
        _telefon.Properties.MaskSettings.Set("mask", "0000 000 00 00");
        _adres = UzunAlan("Adres");
    }

    protected override void KaydiYukle(int id)
    {
        var c = _servis.Getir(id) ?? throw new InvalidOperationException("Çiftlik bulunamadı.");
        _ad.Text = c.Ad;
        _il.Text = c.Il;
        _ilce.Text = c.Ilce;
        _telefon.Text = c.Telefon;
        _adres.Text = c.Adres;
    }

    protected override void Kaydet() => _servis.Kaydet(new Ciftlik
    {
        Id = KayitId ?? 0,
        Ad = _ad.Text.Trim(),
        Il = _il.Text.Trim(),
        Ilce = _ilce.BosIseNull(),
        Telefon = _telefon.BosIseNull(),
        Adres = _adres.BosIseNull()
    });
}
