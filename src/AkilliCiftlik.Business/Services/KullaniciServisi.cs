using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Business.Guvenlik;
using AkilliCiftlik.Business.Validation;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Services;

public class KullaniciServisi() : ServisBase<Kullanici>(new KullaniciDogrulayici())
{
    public const int EnAzSifreUzunlugu = 8;

    /// <summary>Şifre özetleri listeye (ve dolayısıyla ekrana) taşınmaz.</summary>
    public override List<Kullanici> Listele()
    {
        var liste = Repo.Listele();
        liste.ForEach(k => k.SifreOzeti = "");
        return liste;
    }

    public bool HicKullaniciYok() => !Repo.VarMi(k => true);

    /// <summary>Kullanıcıyı kaydeder. Düzenlemede yeni şifre boşsa eski şifre geçerli kalır.</summary>
    public void Kaydet(Kullanici kullanici, string? yeniSifre)
    {
        kullanici.KullaniciAdi = Sadelestir(kullanici.KullaniciAdi);
        if (string.IsNullOrEmpty(yeniSifre))
        {
            if (kullanici.Id == 0) throw new IsKuraliException("Yeni kullanıcı için şifre girilmelidir.");
            kullanici.SifreOzeti = "";
        }
        else
        {
            if (yeniSifre.Length < EnAzSifreUzunlugu)
                throw new IsKuraliException($"Şifre en az {EnAzSifreUzunlugu} karakter olmalıdır.");
            kullanici.SifreOzeti = SifreOzetleyici.Ozetle(yeniSifre);
        }
        Kaydet(kullanici);
    }

    /// <summary>Bilgiler doğruysa kullanıcıyı döndürür. Hata mesajı hangi bilginin yanlış olduğunu söylemez.</summary>
    public Kullanici GirisYap(string kullaniciAdi, string sifre)
    {
        var ad = Sadelestir(kullaniciAdi);
        var kullanici = Repo.Listele(k => k.KullaniciAdi == ad).SingleOrDefault();
        if (kullanici is not { AktifMi: true } || !SifreOzetleyici.Dogrula(sifre, kullanici.SifreOzeti))
            throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");
        return kullanici;
    }

    protected override void EklemedenOnce(Kullanici k)
    {
        if (k.SifreOzeti.Length == 0) throw new IsKuraliException("Yeni kullanıcı için şifre girilmelidir.");
        AdBenzersizMi(k);
    }

    protected override void GuncellemedenOnce(Kullanici k)
    {
        AdBenzersizMi(k);
        var eski = Repo.Getir(k.Id) ?? throw new IsKuraliException("Kullanıcı bulunamadı.");
        if (k.SifreOzeti.Length == 0) k.SifreOzeti = eski.SifreOzeti;
        if (k is not { AktifMi: true, Rol: KullaniciRolu.Yonetici }) SonYoneticiMi(eski);
    }

    protected override void SilmedenOnce(int id)
    {
        if (Oturum.Aktif?.Id == id) throw new IsKuraliException("Oturumu açık olan kullanıcı kendini silemez.");
        if (Repo.Getir(id) is { } k) SonYoneticiMi(k);
    }

    private void SonYoneticiMi(Kullanici k)
    {
        if (k is { AktifMi: true, Rol: KullaniciRolu.Yonetici } &&
            !Repo.VarMi(x => x.Id != k.Id && x.AktifMi && x.Rol == KullaniciRolu.Yonetici))
            throw new IsKuraliException("Sistemde en az bir aktif yönetici kalmalıdır.");
    }

    private void AdBenzersizMi(Kullanici k)
    {
        if (Repo.VarMi(x => x.KullaniciAdi == k.KullaniciAdi && x.Id != k.Id))
            throw new IsKuraliException($"'{k.KullaniciAdi}' kullanıcı adı zaten kullanılıyor.");
    }

    private static string Sadelestir(string ad) => ad.Trim().ToLowerInvariant();
}
