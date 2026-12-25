using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using DevExpress.Drawing.Printing;

namespace AkilliCiftlik.UI.Raporlar;

/// <summary>Tamamlanan satış için alıcı ve satıcının imzalayacağı sözleşme (A4).</summary>
public class SatisSozlesmesi : BelgeBase
{
    public SatisSozlesmesi(Satis satis) : base($"Satis_Sozlesmesi_{satis.Id:0000}", DXPaperKind.A4, yatay: false)
    {
        var hayvan = satis.Ilan?.Hayvan ?? throw new ArgumentException("Satışın ilan ve hayvan bilgisi yüklenmemiş.", nameof(satis));
        var ciftlik = hayvan.Ciftlik;
        var alici = satis.Musteri;

        BaslikEkle("CANLI HAYVAN SATIŞ SÖZLEŞMESİ", $"Sözleşme No: {satis.Id:0000}     Satış Tarihi: {satis.SatisTarihi:dd.MM.yyyy}");

        AltBaslikEkle("1. Taraflar");
        BilgiTablosuEkle(Genislik,
            ("Satıcı", ciftlik?.Ad),
            ("Satıcı adresi", string.Join(" / ", new[] { ciftlik?.Adres, ciftlik?.Ilce, ciftlik?.Il }.Where(s => !string.IsNullOrWhiteSpace(s)))),
            ("Satıcı telefonu", ciftlik?.Telefon),
            ("Alıcı", alici?.AdSoyad),
            ("Alıcı ili", alici?.Il),
            ("Alıcı telefonu", alici?.Telefon));
        Bosluk(40);

        AltBaslikEkle("2. Satılan Hayvan");
        BilgiTablosuEkle(Genislik,
            ("Küpe numarası", hayvan.KupeNo),
            ("Adı", hayvan.Ad),
            ("Tür / Irk", $"{hayvan.Irk?.Tur?.Ad} / {hayvan.Irk?.Ad}"),
            ("Cinsiyet", hayvan.Cinsiyet.Aciklama()),
            ("Doğum tarihi", hayvan.DogumTarihi.ToString("dd.MM.yyyy")),
            ("Ağırlık", $"{hayvan.Agirlik:0.#} kg"));
        Bosluk(40);

        AltBaslikEkle("3. Bedel ve Ödeme");
        BilgiTablosuEkle(Genislik,
            ("Satış bedeli", satis.SatisFiyati.ToString("c2")),
            ("Ödeme şekli", satis.OdemeTuru.Aciklama()));
        Bosluk(40);

        AltBaslikEkle("4. Şartlar");
        ParagrafEkle(
            "a) Satıcı, yukarıda bilgileri verilen hayvanı alıcıya sattığını kabul eder.\n" +
            "b) Alıcı, hayvanı görerek ve inceleyerek teslim aldığını kabul eder.\n" +
            "c) Hayvanın küpe ve kayıt bilgilerinin alıcı adına değiştirilmesi için gereken işlemler taraflarca birlikte yürütülür.\n" +
            "d) Bu sözleşme iki nüsha olarak düzenlenmiş ve taraflarca imzalanmıştır.", 280);
        Bosluk(60);

        ImzaAlaniEkle($"SATICI\n{ciftlik?.Ad}", $"ALICI\n{alici?.AdSoyad}");
        Bosluk(40);
        ParagrafEkle("Bu belge Akıllı Çiftlik uygulaması tarafından oluşturulmuş örnek bir şablondur.", 50);
    }
}
