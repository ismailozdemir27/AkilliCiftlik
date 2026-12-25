using System.Text.RegularExpressions;
using AkilliCiftlik.Entities.Concrete;

namespace AkilliCiftlik.Business.Validation;

public class CiftlikDogrulayici : DogrulayiciBase<Ciftlik>
{
    protected override void KurallariUygula(Ciftlik c, List<string> h)
    {
        Zorunlu(c.Ad, "Çiftlik adı", h);
        EnFazla(c.Ad, 100, "Çiftlik adı", h);
        Zorunlu(c.Il, "İl", h);
        Telefon(c.Telefon, "Telefon", h);
    }
}

public class HayvanDogrulayici : DogrulayiciBase<Hayvan>
{
    // Türkiye küpe formatı: TR + 12 rakam
    private static readonly Regex KupeDeseni = new(@"^TR\d{12}$", RegexOptions.Compiled);

    protected override void KurallariUygula(Hayvan x, List<string> h)
    {
        Zorunlu(x.KupeNo, "Küpe numarası", h);
        if (!string.IsNullOrWhiteSpace(x.KupeNo) && !KupeDeseni.IsMatch(x.KupeNo))
            h.Add("Küpe numarası 'TR' ve ardından 12 rakamdan oluşmalıdır (ör. TR270000000001).");
        EnFazla(x.Ad, 50, "Hayvan adı", h);
        Secilmeli(x.IrkId, "Irk", h);
        Secilmeli(x.CiftlikId, "Çiftlik", h);
        if (x.DogumTarihi > DateTime.Today)
            h.Add("Doğum tarihi gelecekte olamaz.");
        if (x.DogumTarihi < DateTime.Today.AddYears(-30))
            h.Add("Doğum tarihi 30 yıldan eski olamaz.");
        if (x.Agirlik <= 0)
            h.Add("Ağırlık sıfırdan büyük olmalıdır.");
    }
}

public class SaglikKaydiDogrulayici : DogrulayiciBase<SaglikKaydi>
{
    protected override void KurallariUygula(SaglikKaydi x, List<string> h)
    {
        Secilmeli(x.HayvanId, "Hayvan", h);
        Zorunlu(x.Aciklama, "Açıklama", h);
        if (x.Tarih > DateTime.Today)
            h.Add("İşlem tarihi gelecekte olamaz.");
        if (x.Maliyet < 0)
            h.Add("Maliyet negatif olamaz.");
        if (x.SonrakiKontrolTarihi is not null && x.SonrakiKontrolTarihi < x.Tarih)
            h.Add("Sonraki kontrol tarihi işlem tarihinden önce olamaz.");
    }
}

public class SutKaydiDogrulayici : DogrulayiciBase<SutKaydi>
{
    protected override void KurallariUygula(SutKaydi x, List<string> h)
    {
        Secilmeli(x.HayvanId, "Hayvan", h);
        if (x.Tarih > DateTime.Today)
            h.Add("Tarih gelecekte olamaz.");
        if (x.MiktarLitre <= 0 || x.MiktarLitre > 80)
            h.Add("Süt miktarı 0 ile 80 litre arasında olmalıdır.");
    }
}

public class MusteriDogrulayici : DogrulayiciBase<Musteri>
{
    private static readonly Regex EpostaDeseni = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    protected override void KurallariUygula(Musteri x, List<string> h)
    {
        Zorunlu(x.AdSoyad, "Ad soyad", h);
        Zorunlu(x.Telefon, "Telefon", h);
        Telefon(x.Telefon, "Telefon", h);
        if (!string.IsNullOrWhiteSpace(x.Eposta) && !EpostaDeseni.IsMatch(x.Eposta))
            h.Add("E-posta adresi geçersiz.");
    }
}

public class IlanDogrulayici : DogrulayiciBase<Ilan>
{
    protected override void KurallariUygula(Ilan x, List<string> h)
    {
        Secilmeli(x.HayvanId, "Hayvan", h);
        Zorunlu(x.Baslik, "İlan başlığı", h);
        EnFazla(x.Baslik, 150, "İlan başlığı", h);
        EnFazla(x.Aciklama, 2000, "Açıklama", h);
        if (x.Fiyat <= 0)
            h.Add("Fiyat sıfırdan büyük olmalıdır.");
    }
}

public class GiderDogrulayici : DogrulayiciBase<Gider>
{
    protected override void KurallariUygula(Gider x, List<string> h)
    {
        Secilmeli(x.CiftlikId, "Çiftlik", h);
        EnFazla(x.Aciklama, 250, "Açıklama", h);
        if (x.Tutar <= 0)
            h.Add("Tutar sıfırdan büyük olmalıdır.");
        if (x.Tarih > DateTime.Today)
            h.Add("Gider tarihi gelecekte olamaz.");
    }
}

public class KullaniciDogrulayici : DogrulayiciBase<Kullanici>
{
    private static readonly Regex AdDeseni = new(@"^[a-z0-9._]{3,30}$", RegexOptions.Compiled);

    protected override void KurallariUygula(Kullanici x, List<string> h)
    {
        Zorunlu(x.AdSoyad, "Ad soyad", h);
        EnFazla(x.AdSoyad, 100, "Ad soyad", h);
        if (!AdDeseni.IsMatch(x.KullaniciAdi))
            h.Add("Kullanıcı adı 3-30 karakter olmalı; yalnızca İngilizce harf, rakam, nokta ve alt çizgi içermelidir.");
    }
}

public class SatisDogrulayici : DogrulayiciBase<Satis>
{
    protected override void KurallariUygula(Satis x, List<string> h)
    {
        Secilmeli(x.IlanId, "İlan", h);
        Secilmeli(x.MusteriId, "Müşteri", h);
        if (x.SatisFiyati <= 0)
            h.Add("Satış fiyatı sıfırdan büyük olmalıdır.");
        if (x.SatisTarihi > DateTime.Today)
            h.Add("Satış tarihi gelecekte olamaz.");
    }
}
