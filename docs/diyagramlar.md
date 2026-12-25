# Diyagramlar

## Veritabanı (ER)

Tablolar Code-First olarak oluşturulur; kurallar `Yapilandirmalar.cs` içinde Fluent API ile tanımlıdır.
Her tabloda ayrıca `OlusturmaTarihi` ve `GuncellemeTarihi` alanları bulunur (`BaseEntity`).

```mermaid
erDiagram
    TURLER ||--o{ IRKLAR : "içerir"
    IRKLAR ||--o{ HAYVANLAR : "sınıflar"
    CIFTLIKLER ||--o{ HAYVANLAR : "barındırır"
    HAYVANLAR ||--o{ SAGLIK_KAYITLARI : "görür"
    HAYVANLAR ||--o{ SUT_KAYITLARI : "üretir"
    HAYVANLAR ||--o{ ILANLAR : "satışa çıkar"
    ILANLAR ||--o| SATISLAR : "sonuçlanır"
    MUSTERILER ||--o{ SATISLAR : "satın alır"
    CIFTLIKLER ||--o{ GIDERLER : "harcar"
    HAYVANLAR |o--o{ GIDERLER : "isteğe bağlı"

    TURLER {
        int Id PK
        string Ad UK
        int Kategori
    }
    IRKLAR {
        int Id PK
        string Ad
        int TurId FK
    }
    CIFTLIKLER {
        int Id PK
        string Ad
        string Il
        string Ilce
        string Adres
        string Telefon
    }
    HAYVANLAR {
        int Id PK
        string KupeNo UK
        string Ad
        int Cinsiyet
        date DogumTarihi
        decimal Agirlik
        int Durum
        string Notlar
        int IrkId FK
        int CiftlikId FK
    }
    SAGLIK_KAYITLARI {
        int Id PK
        int HayvanId FK
        date Tarih
        int IslemTuru
        string Aciklama
        string Veteriner
        decimal Maliyet
        date SonrakiKontrolTarihi
    }
    SUT_KAYITLARI {
        int Id PK
        int HayvanId FK
        date Tarih
        decimal MiktarLitre
    }
    ILANLAR {
        int Id PK
        int HayvanId FK
        string Baslik
        string Aciklama
        date IlanTarihi
        int Durum
        decimal Fiyat
    }
    MUSTERILER {
        int Id PK
        string AdSoyad
        string Telefon
        string Eposta
        string Il
    }
    SATISLAR {
        int Id PK
        int IlanId FK
        int MusteriId FK
        date SatisTarihi
        decimal SatisFiyati
        int OdemeTuru
    }
    GIDERLER {
        int Id PK
        int CiftlikId FK
        int HayvanId FK
        int Tur
        date Tarih
        decimal Tutar
        string Aciklama
    }
    KULLANICILAR {
        int Id PK
        string KullaniciAdi UK
        string AdSoyad
        string SifreOzeti
        string KurtarmaOzeti
        int Rol
        bool AktifMi
    }
```

- `HAYVANLAR.KupeNo` ve `SUT_KAYITLARI (HayvanId, Tarih)` benzersizdir.
- Hayvan silinince sağlık ve süt kayıtları da silinir; diğer ilişkilerde bağlı kayıt varsa silme engellenir.

## Sınıflar: varlıklar

```mermaid
classDiagram
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime OlusturmaTarihi
        +DateTime? GuncellemeTarihi
        +string GorunenAd*
        +ToString() string
    }
    class Hayvan {
        -decimal _agirlik
        +string KupeNo
        +decimal Agirlik
        +HayvanDurumu Durum
        +int YasAy
    }
    class Ilan {
        -decimal _fiyat
        +string Baslik
        +decimal Fiyat
        +IlanDurumu Durum
    }
    class SutKaydi {
        -decimal _miktarLitre
        +DateTime Tarih
        +decimal MiktarLitre
    }
    class SaglikKaydi {
        +SaglikIslemTuru IslemTuru
        +decimal Maliyet
    }
    class Satis {
        +decimal SatisFiyati
        +OdemeTuru OdemeTuru
    }
    BaseEntity <|-- Ciftlik
    BaseEntity <|-- Tur
    BaseEntity <|-- Irk
    BaseEntity <|-- Hayvan
    BaseEntity <|-- SaglikKaydi
    BaseEntity <|-- SutKaydi
    BaseEntity <|-- Ilan
    BaseEntity <|-- Musteri
    BaseEntity <|-- Satis
    BaseEntity <|-- Gider
    BaseEntity <|-- Kullanici
```

## Sınıflar: servisler ve veri erişimi

```mermaid
classDiagram
    direction LR
    class IServis~T~ {
        <<interface>>
        +Listele() List~T~
        +Getir(id) T
        +Kaydet(varlik)
        +Sil(id)
    }
    class ServisBase~T~ {
        <<abstract>>
        #IRepository~T~ Repo
        +Kaydet(varlik)
        +Sil(id)
        #EklemedenOnce(varlik)
        #EklendiktenSonra(varlik)
        #GuncellemedenOnce(varlik)
        #GuncellendiktenSonra(varlik)
        #SilmedenOnce(id)
    }
    class IRepository~T~ {
        <<interface>>
    }
    class EfRepository~T~
    class IDogrulayici~T~ {
        <<interface>>
        +Dogrula(varlik)
    }
    class DogrulayiciBase~T~ {
        <<abstract>>
        +Dogrula(varlik)
        #KurallariUygula(varlik, hatalar)*
    }
    IServis~T~ <|.. ServisBase~T~
    IRepository~T~ <|.. EfRepository~T~
    IDogrulayici~T~ <|.. DogrulayiciBase~T~
    ServisBase~T~ --> IRepository~T~
    ServisBase~T~ --> IDogrulayici~T~
    ServisBase~T~ <|-- HayvanServisi
    ServisBase~T~ <|-- IlanServisi
    ServisBase~T~ <|-- SatisServisi
    ServisBase~T~ <|-- KullaniciServisi
    DogrulayiciBase~T~ <|-- HayvanDogrulayici
```

Çiftlik, müşteri, sağlık, süt ve gider servisleriyle diğer doğrulayıcılar da aynı atalardan türer; sade kalması için çizilmemiştir.

## Sınıflar: çok biçimlilik örnekleri

```mermaid
classDiagram
    class DegerHesaplayici {
        <<abstract>>
        #decimal KgFiyati*
        +Hesapla(hayvan) decimal
        #YasKatsayisi(hayvan) decimal
        #CinsiyetKatsayisi(hayvan) decimal
    }
    class DegerHesaplayiciFabrikasi {
        <<static>>
        +Getir(kategori) DegerHesaplayici
        +TahminiDeger(hayvan) decimal
    }
    class IYapayZekaServisi {
        <<interface>>
        +string SaglayiciAdi
        +YanitAlAsync(sistemTalimati, mesajlar) Task~string~
    }
    class HttpYapayZekaServisi {
        <<abstract>>
        +YanitAlAsync(sistemTalimati, mesajlar) Task~string~
        #IstekOlustur(sistemTalimati, mesajlar)*
        #YanitiCoz(yanit)*
    }
    class YapayZekaFabrikasi {
        <<static>>
        +Olustur() IYapayZekaServisi
    }
    DegerHesaplayici <|-- BuyukbasDegerHesaplayici
    DegerHesaplayici <|-- KucukbasDegerHesaplayici
    DegerHesaplayici <|-- KanatliDegerHesaplayici
    DegerHesaplayiciFabrikasi ..> DegerHesaplayici
    IYapayZekaServisi <|.. HttpYapayZekaServisi
    HttpYapayZekaServisi <|-- GeminiServisi
    HttpYapayZekaServisi <|-- OllamaServisi
    YapayZekaFabrikasi ..> IYapayZekaServisi
    CiftlikAsistani --> IYapayZekaServisi
```
