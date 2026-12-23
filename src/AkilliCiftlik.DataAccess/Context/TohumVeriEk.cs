using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace AkilliCiftlik.DataAccess.Context;

/// <summary>
/// Genişletilmiş örnek veriler: hayvan sayısını 40'a çıkarır; satış geçmişi, sağlık ve süt kayıtları ekler.
/// Değerler sabittir (rastgele üretilmez), aksi hâlde her derlemede yeni migration gerekir.
/// </summary>
internal static class TohumVeriEk
{
    private static readonly DateTime T = new(2026, 12, 23);

    public static void Ekle(ModelBuilder mb)
    {
        mb.Entity<Ciftlik>().HasData(
            new Ciftlik { Id = 3, Ad = "Harput Süt Çiftliği", Il = "Elazığ", Ilce = "Merkez", Telefon = "0424 000 00 00", OlusturmaTarihi = T });

        mb.Entity<Musteri>().HasData(
            M(3, "Mustafa Kılıç", "Elazığ"), M(4, "Zeynep Arslan", "Malatya"), M(5, "Hasan Çelik", "Diyarbakır"),
            M(6, "Emine Koç", "Kahramanmaraş"), M(7, "İbrahim Doğan", "Gaziantep"), M(8, "Hatice Aydın", "Adana"));

        const Cinsiyet D = Cinsiyet.Disi, E = Cinsiyet.Erkek;
        const HayvanDurumu Satista = HayvanDurumu.Satista, Satildi = HayvanDurumu.Satildi;
        mb.Entity<Hayvan>().HasData(
            // Sığırlar
            H(7, "Papatya", 1, 3, D, 2021, 9, 14, 610), H(8, "Nazlı", 1, 3, D, 2022, 1, 8, 595),
            H(9, "Gülizar", 2, 3, D, 2020, 11, 23, 680), H(10, "Ceylan", 3, 3, D, 2022, 5, 30, 560),
            H(11, "Yıldız", 1, 1, D, 2023, 2, 17, 540), H(12, "Bahar", 2, 1, D, 2021, 4, 5, 665),
            H(13, "Aslan", 2, 2, E, 2024, 3, 11, 565, Satista), H(14, "Duman", 3, 2, E, 2024, 7, 19, 455),
            H(15, "Kara", 4, 2, E, 2024, 2, 28, 390, Satista), H(16, "Fındık", 4, 1, D, 2022, 10, 3, 340),
            H(17, "Poyraz", 2, 2, E, 2025, 1, 15, 410), H(18, "Şimşek", 1, 3, E, 2025, 6, 9, 285),
            H(19, "Pınar", 1, 3, D, 2025, 8, 21, 230), H(20, "Boran", 2, 2, E, 2023, 11, 6, 610, Satildi),
            H(21, "Çakır", 3, 2, E, 2023, 12, 18, 590, Satildi),
            // Mandalar
            H(22, "Karagöz", 5, 3, D, 2020, 8, 12, 590), H(23, "Maviş", 5, 3, D, 2021, 3, 27, 565),
            H(24, "Paşa", 5, 3, E, 2023, 9, 4, 620),
            // Koyunlar
            H(25, "Kıvırcık", 6, 2, D, 2023, 1, 22, 64), H(26, "Bulut", 6, 2, E, 2024, 2, 14, 82, Satista),
            H(27, "Kar", 7, 1, D, 2022, 12, 9, 58), H(28, "Yaman", 7, 1, E, 2024, 3, 3, 76),
            H(29, "Lale", 8, 1, D, 2023, 3, 18, 55), H(30, "Menekşe", 8, 1, D, 2023, 11, 25, 52),
            H(31, "Koçero", 7, 2, E, 2023, 4, 7, 88, Satildi), H(32, "Zeytin", 6, 2, D, 2024, 12, 20, 44),
            // Keçiler
            H(33, "Elmas", 9, 3, D, 2022, 6, 16, 58), H(34, "İnci", 9, 3, D, 2023, 5, 2, 53),
            H(35, "Çıtır", 10, 2, D, 2023, 10, 13, 46), H(36, "Efe", 10, 2, E, 2024, 1, 29, 61),
            H(37, "Sakız", 9, 1, E, 2023, 7, 8, 72, Satildi),
            // Tavuklar
            H(38, "Çilli", 11, 1, D, 2026, 2, 10, 1.8m), H(39, "Sultan", 11, 1, D, 2026, 2, 10, 1.9m),
            H(40, "Pullu", 11, 1, D, 2026, 3, 5, 1.7m));

        // Satılanların ilanı ve satışı; "Satışta" olanların aktif ilanı
        mb.Entity<Ilan>().HasData(
            I(2, 20, "Satılık Simental Tosun - 610 kg", 198000, new(2026, 8, 20), IlanDurumu.Satildi),
            I(3, 31, "Satılık Akkaraman Koç - 88 kg", 27500, new(2026, 9, 14), IlanDurumu.Satildi),
            I(4, 21, "Satılık Montofon Tosun - 590 kg", 189000, new(2026, 10, 10), IlanDurumu.Satildi),
            I(5, 37, "Satılık Saanen Teke - 72 kg", 21000, new(2026, 11, 8), IlanDurumu.Satildi),
            I(6, 13, "Satılık Simental Dana - 565 kg", 186000, new(2026, 12, 10), IlanDurumu.Aktif),
            I(7, 15, "Satılık Yerli Kara Tosun - 390 kg", 118000, new(2026, 12, 14), IlanDurumu.Aktif),
            I(8, 26, "Satılık Merinos Koç - 82 kg", 25500, new(2026, 12, 18), IlanDurumu.Aktif));

        mb.Entity<Satis>().HasData(
            new Satis { Id = 1, IlanId = 2, MusteriId = 1, SatisTarihi = new(2026, 9, 5), SatisFiyati = 195000, OdemeTuru = OdemeTuru.Havale, OlusturmaTarihi = T },
            new Satis { Id = 2, IlanId = 3, MusteriId = 6, SatisTarihi = new(2026, 10, 2), SatisFiyati = 27000, OdemeTuru = OdemeTuru.Nakit, OlusturmaTarihi = T },
            new Satis { Id = 3, IlanId = 4, MusteriId = 3, SatisTarihi = new(2026, 11, 1), SatisFiyati = 185000, OdemeTuru = OdemeTuru.Vadeli, OlusturmaTarihi = T },
            new Satis { Id = 4, IlanId = 5, MusteriId = 4, SatisTarihi = new(2026, 12, 3), SatisFiyati = 20500, OdemeTuru = OdemeTuru.Nakit, OlusturmaTarihi = T });

        const SaglikIslemTuru Asi = SaglikIslemTuru.Asi, Tedavi = SaglikIslemTuru.Tedavi, Muayene = SaglikIslemTuru.Muayene;
        mb.Entity<SaglikKaydi>().HasData(
            S(4, 7, new(2026, 7, 2), Asi, "Şap aşısı", 150, new(2027, 1, 2)),
            S(5, 8, new(2026, 7, 2), Asi, "Şap aşısı", 150, new(2027, 1, 2)),
            S(6, 9, new(2026, 12, 15), Muayene, "Gebelik muayenesi, 5 aylık gebe", 400, new(2027, 1, 15)),
            S(7, 10, new(2026, 12, 11), Tedavi, "Ayak iltihabı tedavisi", 750, new(2026, 12, 26)),
            S(8, 11, new(2026, 11, 20), Asi, "Brusella aşısı", 180, null),
            S(9, 12, new(2026, 12, 16), Tedavi, "Mastitis tedavisi", 900, new(2026, 12, 21)),
            S(10, 14, new(2026, 10, 25), Muayene, "Genel sağlık kontrolü", 300, null),
            S(11, 19, new(2026, 12, 1), Asi, "Buzağı septisemi aşısı", 120, new(2026, 12, 29)),
            S(12, 22, new(2026, 9, 18), Asi, "Şap aşısı", 150, new(2027, 3, 18)),
            S(13, 24, new(2026, 11, 5), SaglikIslemTuru.Ameliyat, "Boynuz kırığı operasyonu", 2400, new(2026, 12, 5)),
            S(14, 25, new(2026, 10, 12), Asi, "Çiçek aşısı", 40, null),
            S(15, 27, new(2026, 12, 4), Tedavi, "İç parazit ilaçlaması", 60, new(2027, 1, 4)),
            S(16, 29, new(2026, 10, 12), Asi, "Çiçek aşısı", 40, null),
            S(17, 33, new(2026, 11, 28), Muayene, "Gebelik muayenesi", 250, new(2026, 12, 28)),
            S(18, 36, new(2026, 12, 16), Tedavi, "Solunum yolu enfeksiyonu tedavisi", 350, new(2026, 12, 24)));

        // Süt: hayvan → günlük ortalama litre. 17 Kasım - 22 Aralık arası her gün bir kayıt.
        var verimler = new (int HayvanId, decimal Litre)[]
        {
            (1, 27), (2, 24), (7, 25), (8, 24), (9, 21), (10, 19), (12, 22), (22, 9), (23, 8), (33, 3), (34, 2.5m)
        };
        var sut = new List<SutKaydi>();
        int id = 29; // ilk 28 kayıt TohumVeri'de
        for (var gun = new DateTime(2026, 11, 17); gun <= new DateTime(2026, 12, 22); gun = gun.AddDays(1))
            foreach (var (hayvanId, litre) in verimler)
            {
                if (hayvanId <= 2 && gun < new DateTime(2026, 12, 1)) continue; // TohumVeri'de var
                var miktar = litre + ((gun.DayOfYear + hayvanId * 3) % 5 - 2) * (litre >= 15 ? 0.6m : 0.2m);
                // 12 numaralı hayvanda mastitis döneminde (16 Aralık sonrası) verim düşer.
                if (hayvanId == 12 && gun >= new DateTime(2026, 12, 16)) miktar -= 7;
                sut.Add(new SutKaydi { Id = id++, HayvanId = hayvanId, Tarih = gun, MiktarLitre = miktar, OlusturmaTarihi = T });
            }
        mb.Entity<SutKaydi>().HasData(sut);
    }

    private static Hayvan H(int id, string ad, int irk, int ciftlik, Cinsiyet c, int yil, int ay, int gun, decimal kg,
        HayvanDurumu durum = HayvanDurumu.Aktif) => new()
    {
        Id = id, Ad = ad, IrkId = irk, CiftlikId = ciftlik, Cinsiyet = c, DogumTarihi = new(yil, ay, gun), Agirlik = kg, Durum = durum,
        KupeNo = $"TR{ciftlik switch { 1 => "27", 2 => "46", _ => "23" }}{id:0000000000}", OlusturmaTarihi = T
    };

    private static Musteri M(int id, string ad, string il) =>
        new() { Id = id, AdSoyad = ad, Il = il, Telefon = $"0530 000 00 {id:00}", OlusturmaTarihi = T };

    private static Ilan I(int id, int hayvan, string baslik, decimal fiyat, DateTime tarih, IlanDurumu durum) =>
        new() { Id = id, HayvanId = hayvan, Baslik = baslik, Fiyat = fiyat, IlanTarihi = tarih, Durum = durum, Aciklama = "Sağlıklı, aşıları tam.", OlusturmaTarihi = T };

    private static SaglikKaydi S(int id, int hayvan, DateTime tarih, SaglikIslemTuru tur, string aciklama, decimal maliyet, DateTime? sonraki) =>
        new() { Id = id, HayvanId = hayvan, Tarih = tarih, IslemTuru = tur, Aciklama = aciklama, Maliyet = maliyet, SonrakiKontrolTarihi = sonraki,
                Veteriner = id % 2 == 0 ? "Vet. Hek. Ayşe Kaya" : "Vet. Hek. Mehmet Demir", OlusturmaTarihi = T };
}
