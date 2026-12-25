using AkilliCiftlik.Business.Degerleme;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using DevExpress.Drawing.Printing;

namespace AkilliCiftlik.UI.Raporlar;

/// <summary>Hayvanın bilgilerini, QR kodunu ve son sağlık kayıtlarını içeren kart (A5 yatay).</summary>
public class HayvanKimlikKarti : BelgeBase
{
    private const int EnFazlaSaglikKaydi = 4;

    public HayvanKimlikKarti(Hayvan hayvan, IEnumerable<SaglikKaydi> saglikKayitlari)
        : base($"Kimlik_Karti_{hayvan.KupeNo}", DXPaperKind.A5, yatay: true)
    {
        BaslikEkle($"HAYVAN KİMLİK KARTI  -  {hayvan.Ad ?? hayvan.KupeNo}", $"{hayvan.Ciftlik?.GorunenAd}     Düzenleme: {DateTime.Today:dd.MM.yyyy}");

        const float qrBoyutu = 420;
        var ust = SimdikiY;
        QrKodEkle(QrMetni(hayvan), Genislik - qrBoyutu, ust + 10, qrBoyutu);
        BilgiTablosuEkle(Genislik - qrBoyutu - 40,
            ("Küpe numarası", hayvan.KupeNo),
            ("Tür / Irk", $"{hayvan.Irk?.Tur?.Ad} / {hayvan.Irk?.Ad}"),
            ("Cinsiyet", hayvan.Cinsiyet.Aciklama()),
            ("Doğum tarihi", $"{hayvan.DogumTarihi:dd.MM.yyyy}  ({hayvan.YasAy} aylık)"),
            ("Ağırlık", $"{hayvan.Agirlik:0.#} kg"),
            ("Durum", hayvan.Durum.Aciklama()),
            ("Tahmini değer", DegerHesaplayiciFabrikasi.TahminiDeger(hayvan).ToString("c0")));
        Bosluk(35);

        AltBaslikEkle("Son Sağlık Kayıtları");
        var kayitlar = saglikKayitlari.OrderByDescending(s => s.Tarih).Take(EnFazlaSaglikKaydi).ToList();
        if (kayitlar.Count == 0)
            ParagrafEkle("Kayıt yok.", 60);
        else
            TabloEkle(Genislik, [0.15f, 0.15f, 0.45f, 0.25f],
                kayitlar.Select(s => new[] { s.Tarih.ToString("dd.MM.yyyy"), s.IslemTuru.Aciklama(), s.Aciklama, s.Veteriner ?? "-" })
                    .Prepend(["Tarih", "İşlem", "Açıklama", "Veteriner"]),
                ilkSatirBaslik: true);
    }

    /// <summary>Telefonla okutulunca görünen metin.</summary>
    private static string QrMetni(Hayvan h) =>
        $"Küpe No: {h.KupeNo}\nAdı: {h.Ad}\nTür: {h.Irk?.Tur?.Ad} / {h.Irk?.Ad}\nDoğum: {h.DogumTarihi:dd.MM.yyyy}\nÇiftlik: {h.Ciftlik?.Ad}";
}
