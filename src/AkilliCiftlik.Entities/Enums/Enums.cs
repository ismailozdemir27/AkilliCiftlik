using System.ComponentModel.DataAnnotations;

namespace AkilliCiftlik.Entities.Enums;

// [Display(Name = ...)] arayüzde gösterilecek Türkçe metni belirtir.

public enum HayvanKategorisi
{
    [Display(Name = "Büyükbaş")] Buyukbas = 1,
    [Display(Name = "Küçükbaş")] Kucukbas = 2,
    [Display(Name = "Kanatlı")] Kanatli = 3
}

public enum Cinsiyet
{
    [Display(Name = "Dişi")] Disi = 1,
    [Display(Name = "Erkek")] Erkek = 2
}

public enum HayvanDurumu
{
    [Display(Name = "Aktif")] Aktif = 1,
    [Display(Name = "Satışta")] Satista = 2,
    [Display(Name = "Satıldı")] Satildi = 3,
    [Display(Name = "Öldü")] Oldu = 4
}

public enum SaglikIslemTuru
{
    [Display(Name = "Aşı")] Asi = 1,
    [Display(Name = "Tedavi")] Tedavi = 2,
    [Display(Name = "Muayene")] Muayene = 3,
    [Display(Name = "Ameliyat")] Ameliyat = 4
}

public enum IlanDurumu
{
    [Display(Name = "Aktif")] Aktif = 1,
    [Display(Name = "Satıldı")] Satildi = 2,
    [Display(Name = "İptal Edildi")] IptalEdildi = 3
}

public enum GiderTuru
{
    [Display(Name = "Yem")] Yem = 1,
    [Display(Name = "İşçilik")] Iscilik = 2,
    [Display(Name = "Elektrik / Su")] Enerji = 3,
    [Display(Name = "Nakliye")] Nakliye = 4,
    [Display(Name = "Bakım / Malzeme")] Bakim = 5,
    [Display(Name = "Diğer")] Diger = 6
}

public enum KullaniciRolu
{
    [Display(Name = "Yönetici")] Yonetici = 1,
    [Display(Name = "Veteriner")] Veteriner = 2,
    [Display(Name = "Çiftlik Çalışanı")] Calisan = 3
}

public enum OdemeTuru
{
    [Display(Name = "Nakit")] Nakit = 1,
    [Display(Name = "Havale / EFT")] Havale = 2,
    [Display(Name = "Kredi Kartı")] KrediKarti = 3,
    [Display(Name = "Vadeli")] Vadeli = 4
}
