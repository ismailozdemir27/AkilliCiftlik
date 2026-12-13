using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace AkilliCiftlik.DataAccess.Context;

/// <summary>Veritabanı ilk oluşturulduğunda eklenen örnek veriler (demo için).</summary>
internal static class TohumVeri
{
    private static readonly DateTime T = new(2026, 12, 1);

    public static void Ekle(ModelBuilder mb)
    {
        mb.Entity<Tur>().HasData(
            new Tur { Id = 1, Ad = "Sığır", Kategori = HayvanKategorisi.Buyukbas, OlusturmaTarihi = T },
            new Tur { Id = 2, Ad = "Manda", Kategori = HayvanKategorisi.Buyukbas, OlusturmaTarihi = T },
            new Tur { Id = 3, Ad = "Koyun", Kategori = HayvanKategorisi.Kucukbas, OlusturmaTarihi = T },
            new Tur { Id = 4, Ad = "Keçi", Kategori = HayvanKategorisi.Kucukbas, OlusturmaTarihi = T },
            new Tur { Id = 5, Ad = "Tavuk", Kategori = HayvanKategorisi.Kanatli, OlusturmaTarihi = T });

        mb.Entity<Irk>().HasData(
            new Irk { Id = 1, TurId = 1, Ad = "Holstein", OlusturmaTarihi = T },
            new Irk { Id = 2, TurId = 1, Ad = "Simental", OlusturmaTarihi = T },
            new Irk { Id = 3, TurId = 1, Ad = "Montofon", OlusturmaTarihi = T },
            new Irk { Id = 4, TurId = 1, Ad = "Yerli Kara", OlusturmaTarihi = T },
            new Irk { Id = 5, TurId = 2, Ad = "Anadolu Mandası", OlusturmaTarihi = T },
            new Irk { Id = 6, TurId = 3, Ad = "Merinos", OlusturmaTarihi = T },
            new Irk { Id = 7, TurId = 3, Ad = "Akkaraman", OlusturmaTarihi = T },
            new Irk { Id = 8, TurId = 3, Ad = "İvesi", OlusturmaTarihi = T },
            new Irk { Id = 9, TurId = 4, Ad = "Saanen", OlusturmaTarihi = T },
            new Irk { Id = 10, TurId = 4, Ad = "Kıl Keçisi", OlusturmaTarihi = T },
            new Irk { Id = 11, TurId = 5, Ad = "Leghorn", OlusturmaTarihi = T });

        mb.Entity<Ciftlik>().HasData(
            new Ciftlik { Id = 1, Ad = "Yeşilvadi Çiftliği", Il = "Gaziantep", Ilce = "Şahinbey", Telefon = "0342 000 00 00", OlusturmaTarihi = T },
            new Ciftlik { Id = 2, Ad = "Toros Besi Çiftliği", Il = "Kahramanmaraş", Ilce = "Onikişubat", Telefon = "0344 000 00 00", OlusturmaTarihi = T });

        mb.Entity<Hayvan>().HasData(
            new Hayvan { Id = 1, KupeNo = "TR270000000001", Ad = "Sarıkız", IrkId = 1, CiftlikId = 1, Cinsiyet = Cinsiyet.Disi, DogumTarihi = new(2022, 3, 15), Agirlik = 620, OlusturmaTarihi = T },
            new Hayvan { Id = 2, KupeNo = "TR270000000002", Ad = "Benekli", IrkId = 1, CiftlikId = 1, Cinsiyet = Cinsiyet.Disi, DogumTarihi = new(2021, 6, 2), Agirlik = 645, OlusturmaTarihi = T },
            new Hayvan { Id = 3, KupeNo = "TR270000000003", Ad = "Karabaş", IrkId = 2, CiftlikId = 1, Cinsiyet = Cinsiyet.Erkek, DogumTarihi = new(2024, 1, 20), Agirlik = 540, Durum = HayvanDurumu.Satista, OlusturmaTarihi = T },
            new Hayvan { Id = 4, KupeNo = "TR460000000004", Ad = "Pamuk", IrkId = 6, CiftlikId = 2, Cinsiyet = Cinsiyet.Disi, DogumTarihi = new(2023, 4, 10), Agirlik = 62, OlusturmaTarihi = T },
            new Hayvan { Id = 5, KupeNo = "TR460000000005", Ad = "Boncuk", IrkId = 9, CiftlikId = 2, Cinsiyet = Cinsiyet.Disi, DogumTarihi = new(2023, 2, 5), Agirlik = 55, OlusturmaTarihi = T },
            new Hayvan { Id = 6, KupeNo = "TR460000000006", Ad = "Tosun", IrkId = 3, CiftlikId = 2, Cinsiyet = Cinsiyet.Erkek, DogumTarihi = new(2024, 5, 12), Agirlik = 480, OlusturmaTarihi = T });

        mb.Entity<SaglikKaydi>().HasData(
            new SaglikKaydi { Id = 1, HayvanId = 1, Tarih = new(2026, 10, 5), IslemTuru = SaglikIslemTuru.Asi, Aciklama = "Şap aşısı", Veteriner = "Vet. Hek. Ayşe Kaya", Maliyet = 150, SonrakiKontrolTarihi = new(2027, 4, 5), OlusturmaTarihi = T },
            new SaglikKaydi { Id = 2, HayvanId = 2, Tarih = new(2026, 11, 12), IslemTuru = SaglikIslemTuru.Tedavi, Aciklama = "Mastitis tedavisi, 5 gün antibiyotik", Veteriner = "Vet. Hek. Ayşe Kaya", Maliyet = 900, SonrakiKontrolTarihi = new(2026, 11, 20), OlusturmaTarihi = T },
            new SaglikKaydi { Id = 3, HayvanId = 4, Tarih = new(2026, 9, 1), IslemTuru = SaglikIslemTuru.Asi, Aciklama = "Çiçek aşısı", Veteriner = "Vet. Hek. Mehmet Demir", Maliyet = 40, OlusturmaTarihi = T });

        var sutKayitlari = new List<SutKaydi>();
        int id = 1;
        for (int gun = 0; gun < 14; gun++)
        {
            var tarih = new DateTime(2026, 11, 17).AddDays(gun);
            sutKayitlari.Add(new SutKaydi { Id = id++, HayvanId = 1, Tarih = tarih, MiktarLitre = 26 + (gun % 4), OlusturmaTarihi = T });
            // 2 numaralı hayvanda tedavi sonrası verim düşüşü (yapay zeka analizinde fark edilmesi için)
            sutKayitlari.Add(new SutKaydi { Id = id++, HayvanId = 2, Tarih = tarih, MiktarLitre = gun < 7 ? 30 - gun : 22 + (gun % 2), OlusturmaTarihi = T });
        }
        mb.Entity<SutKaydi>().HasData(sutKayitlari);

        mb.Entity<Musteri>().HasData(
            new Musteri { Id = 1, AdSoyad = "Ahmet Yılmaz", Telefon = "0532 000 00 01", Il = "Gaziantep", OlusturmaTarihi = T },
            new Musteri { Id = 2, AdSoyad = "Fatma Şahin", Telefon = "0533 000 00 02", Il = "Adana", OlusturmaTarihi = T });

        mb.Entity<Ilan>().HasData(
            new Ilan { Id = 1, HayvanId = 3, Baslik = "Satılık Simental Dana - 540 kg", Aciklama = "Sağlıklı, aşıları tam, besiye uygun.", Fiyat = 165000, IlanTarihi = new(2026, 12, 1), OlusturmaTarihi = T });
    }
}
