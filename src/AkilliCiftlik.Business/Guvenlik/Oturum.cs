using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Guvenlik;

/// <summary>Yetki verilebilen ekranlar.</summary>
public enum Modul
{
    Gosterge, Hayvanlar, Saglik, Sut, Ciftlikler, Ilanlar, Satislar, Musteriler,
    Giderler, KarZarar, Asistan, SaglikDanismani, Kullanicilar
}

/// <summary>Hangi rolün hangi ekranı görebileceği ve değiştirebileceği.</summary>
public static class Yetkiler
{
    private static readonly Modul[] Tumu = Enum.GetValues<Modul>();

    private static readonly Dictionary<KullaniciRolu, (Modul[] Gorur, Modul[] Degistirir)> Tablo = new()
    {
        [KullaniciRolu.Yonetici] = (Tumu, Tumu),
        [KullaniciRolu.Veteriner] = (
            [Modul.Hayvanlar, Modul.Saglik, Modul.Sut, Modul.SaglikDanismani],
            [Modul.Saglik]),
        [KullaniciRolu.Calisan] = (
            [Modul.Hayvanlar, Modul.Sut, Modul.Giderler],
            [Modul.Hayvanlar, Modul.Sut, Modul.Giderler])
    };

    public static bool Gorebilir(KullaniciRolu rol, Modul modul) => Tablo[rol].Gorur.Contains(modul);
    public static bool Degistirebilir(KullaniciRolu rol, Modul modul) => Tablo[rol].Degistirir.Contains(modul);
}

/// <summary>Giriş yapan kullanıcı. Kimse giriş yapmamışsa hiçbir yetki verilmez.</summary>
public static class Oturum
{
    public static Kullanici? Aktif { get; private set; }

    public static void Baslat(Kullanici kullanici) => Aktif = kullanici;
    public static void Kapat() => Aktif = null;

    public static bool Gorebilir(Modul modul) => Aktif is { } k && Yetkiler.Gorebilir(k.Rol, modul);
    public static bool Degistirebilir(Modul modul) => Aktif is { } k && Yetkiler.Degistirebilir(k.Rol, modul);
}
