using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Services;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using AkilliCiftlik.UI.Ortak;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Formlar;

public class KullaniciListeFormu() : ListeFormuBase("Kullanıcılar", Modul.Kullanicilar)
{
    private readonly KullaniciServisi _servis = new();

    protected override object VeriGetir() => _servis.Listele();

    protected override void SutunlariDuzenle()
    {
        OrtakAlanlariGizle();
        if (Sutun(nameof(Kullanici.SifreOzeti)) is { } ozet) Gorunum.Columns.Remove(ozet);
        if (Sutun(nameof(Kullanici.KurtarmaOzeti)) is { } kurtarma) Gorunum.Columns.Remove(kurtarma);
        Baslik(nameof(Kullanici.KullaniciAdi), "Kullanıcı Adı");
        Baslik(nameof(Kullanici.AdSoyad), "Ad Soyad");
        Baslik(nameof(Kullanici.AktifMi), "Aktif");
        EnumSutunu<KullaniciRolu>(nameof(Kullanici.Rol));
    }

    protected override bool DuzenlemeFormuAc(int? id)
    {
        using var form = new KullaniciDuzenleFormu(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _servis.Sil(id);
}

public class KullaniciDuzenleFormu(int? id) : DuzenleFormuBase("Kullanıcı", id)
{
    private readonly KullaniciServisi _servis = new();
    private TextEdit _kullaniciAdi = null!, _adSoyad = null!, _sifre = null!;
    private ImageComboBoxEdit _rol = null!;
    private CheckEdit _aktif = null!;

    protected override void AlanlariOlustur()
    {
        _adSoyad = Alan("Ad Soyad", new TextEdit());
        _kullaniciAdi = Alan("Kullanıcı Adı", new TextEdit());
        _sifre = Alan("Şifre", new TextEdit());
        _sifre.Properties.UseSystemPasswordChar = true;
        _sifre.Properties.NullValuePrompt = YeniKayit
            ? $"En az {KullaniciServisi.EnAzSifreUzunlugu} karakter"
            : "Değiştirmek istemiyorsanız boş bırakın";
        _rol = Alan("Rol", EditorYardimcisi.EnumEditor<KullaniciRolu>());
        _rol.EditValue = KullaniciRolu.Calisan;
        _aktif = Alan("Durum", new CheckEdit { Text = "Giriş yapabilir", Checked = true });
    }

    protected override void KaydiYukle(int id)
    {
        var k = _servis.Getir(id) ?? throw new InvalidOperationException("Kullanıcı bulunamadı.");
        _adSoyad.Text = k.AdSoyad;
        _kullaniciAdi.Text = k.KullaniciAdi;
        _rol.EditValue = k.Rol;
        _aktif.Checked = k.AktifMi;
    }

    protected override void Kaydet() => _servis.Kaydet(new Kullanici
    {
        Id = KayitId ?? 0,
        AdSoyad = _adSoyad.Text.Trim(),
        KullaniciAdi = _kullaniciAdi.Text,
        Rol = _rol.EditValue as KullaniciRolu? ?? KullaniciRolu.Calisan,
        AktifMi = _aktif.Checked
    }, _sifre.Text);
}
