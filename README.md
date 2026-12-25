# Akıllı Çiftlik Yönetimi ve Canlı Hayvan Pazarı Otomasyonu

Nesne Tabanlı Programlama dersi dönem projesi. Çiftlikteki hayvanları, sağlık ve süt kayıtlarını yöneten,
hayvanların canlı hayvan pazarında ilana çıkarılıp satılmasını sağlayan ve **yapay zeka destekli**
bir Windows masaüstü uygulamasıdır.

![Gösterge paneli](docs/ekranlar/gosterge-paneli.png)

## Özellikler

| Modül | Açıklama |
|---|---|
| Gösterge Paneli | Özet kartlar, türlere göre hayvan dağılımı, günlük süt üretimi ve aylık satış grafikleri, yaklaşan sağlık kontrolleri |
| Hayvanlar | Küpe no, ırk, çiftlik, yaş, ağırlık, durum; kategoriye göre **tahmini piyasa değeri** |
| Sağlık Kayıtları | Aşı / tedavi / muayene; kontrol tarihi geçenler kırmızı, yaklaşanlar turuncu |
| Süt Üretimi | Günlük süt kayıtları, toplamlar |
| Pazar İlanları | İlan oluşturma, tahmini değerden fiyat önerisi |
| Satışlar | Satış yapılınca ilan ve hayvan otomatik olarak "Satıldı" olur |
| Müşteriler, Çiftlikler | Tanım ekranları |
| Giderler, Kâr / Zarar | Yem, işçilik gibi masraflar; seçilen dönemin gelir, gider ve net kârı, hayvan bazında sonuç |
| Belgeler | Satış sözleşmesi ve QR kodlu hayvan kimlik kartı; PDF'e aktarma ve yazdırma |
| Giriş ve roller | Şifreli giriş; her rol yalnızca yetkili olduğu ekranları görür |
| Tüm listeler | Arama, gruplama, sıralama, Excel'e aktarma, yazdırma/önizleme |

### Roller
| Rol | Görebildiği ekranlar |
|---|---|
| Yönetici | Tüm ekranlar ve kullanıcı yönetimi |
| Veteriner | Sağlık kayıtları, sağlık danışmanı; hayvanlar ve süt üretimi (salt okunur) |
| Çiftlik Çalışanı | Hayvanlar, süt üretimi, giderler |

Hazır kullanıcı veya şifre yoktur: ilk açılışta yönetici hesabını siz oluşturursunuz.
Şifreler veritabanında tuzlanmış PBKDF2 özeti olarak saklanır.

**Şifremi unuttum:** Her kullanıcıya ilk girişinde bir kurtarma kodu gösterilir. Giriş ekranındaki bağlantıdan bu kodla yeni şifre
belirlenir; kod tek kullanımlıktır, ardından yenisi verilir. Kodu olmayan kullanıcıya yönetici yeni şifre verebilir.

### Yapay zeka özellikleri
1. **Çiftlik Asistanı:** Doğal dille soru-cevap. Veritabanındaki güncel kayıtlar her soruda bağlam olarak gönderilir
   ("Yaklaşan aşılar hangileri?", "Süt verimi düşen hayvan var mı?").
2. **İlan metni yazma:** Hayvanın bilgilerinden pazar ilanı açıklaması üretir.
3. **Süt verimi analizi:** Süt kayıtlarındaki eğilimi sağlık kayıtlarıyla ilişkilendirip öneri verir.
4. **Sağlık danışmanı:** Girilen belirtilere göre ön değerlendirme ve aciliyet seviyesi verir (teşhis değildir).

Sağlayıcı olarak **Google Gemini** (ücretsiz API anahtarı) ya da yerel **Ollama** modeli kullanılabilir.

## Ekran görüntüleri
| | |
|---|---|
| ![Hayvanlar](docs/ekranlar/hayvanlar.png) Hayvanlar | ![Sağlık kayıtları](docs/ekranlar/saglik-kayitlari.png) Sağlık kayıtları |
| ![Süt üretimi](docs/ekranlar/sut-uretimi.png) Süt üretimi | ![Pazar ilanları](docs/ekranlar/pazar-ilanlari.png) Pazar ilanları |
| ![Satışlar](docs/ekranlar/satislar.png) Satışlar | ![Çiftlik asistanı](docs/ekranlar/asistan.png) Çiftlik asistanı |
| ![Kâr / zarar](docs/ekranlar/kar-zarar.png) Kâr / zarar | ![Koyu tema](docs/ekranlar/koyu-tema.png) Koyu tema |
| ![Giriş](docs/ekranlar/giris.png) Giriş | ![Hayvan kimlik kartı](docs/ekranlar/kimlik-karti.png) Hayvan kimlik kartı |

## Kullanılan teknolojiler
- C# / .NET 10, Windows Forms, Visual Studio 2026
- DevExpress WinForms 26.1: AccordionControl (menü), GridControl, LayoutControl, ChartControl, XtraReports (belgeler), editörler, yazdırma
- Entity Framework Core 10 + SQLite (Code-First, migration)
- Google Gemini REST API / Ollama (HttpClient)
- Menü ikonları: Google Material Icons (Apache 2.0)

## Mimari (katmanlı yapı)
```
AkilliCiftlik.Entities    → Varlık sınıfları, enumlar (BaseEntity soyut sınıfı)
AkilliCiftlik.DataAccess  → DbContext, Fluent API yapılandırmaları, IRepository<T> / EfRepository<T>, migration
AkilliCiftlik.Business    → Doğrulayıcılar, servisler (iş kuralları), değer hesaplayıcılar, kâr/zarar, yetkiler, yapay zeka servisleri
AkilliCiftlik.UI          → DevExpress formları (ListeFormuBase / DuzenleFormuBase soyut formları) ve raporlar (BelgeBase)
```

### Kullanılan OOP kavramları
| Kavram | Nerede |
|---|---|
| Soyut sınıf + kalıtım | `BaseEntity`, `ServisBase<T>`, `DogrulayiciBase<T>`, `DegerHesaplayici`, `HttpYapayZekaServisi`, `ListeFormuBase`, `DuzenleFormuBase`, `BelgeBase`, `GirisFormuBase` |
| Arayüz (interface) | `IRepository<T>`, `IServis<T>`, `IDogrulayici<T>`, `IYapayZekaServisi` |
| Çok biçimlilik (override) | `GorunenAd`, servislerin `EklemedenOnce/SilmedenOnce` kancaları, `BuyukbasDegerHesaplayici` / `KanatliDegerHesaplayici`, `GeminiServisi` / `OllamaServisi`, `SaveChanges` |
| Kapsülleme | Ağırlık/fiyat/süt miktarı setter'larında doğrulama, `protected` üyeler |
| Generic yapılar | `EfRepository<T> where T : BaseEntity, new()`, `ServisBase<T>`, `AnaForm.Ac<TForm>()`, `EnumDoldur<TEnum>()` |
| Koleksiyonlar | `List<T>`, `Dictionary<HayvanKategorisi, DegerHesaplayici>`, LINQ |
| İstisna yönetimi | `IsKuraliException`, `DogrulamaException`; tüm arayüz işlemleri try/catch ile `Mesaj.Hata()` |
| Tasarım desenleri | Repository, Strategy + Factory (değer hesaplama, yapay zeka sağlayıcısı), Template Method (doğrulama, formlar) |

## Veritabanı
11 tablo: `Ciftlikler`, `Turler`, `Irklar`, `Hayvanlar`, `SaglikKayitlari`, `SutKayitlari`, `Musteriler`, `Ilanlar`, `Satislar`, `Giderler` (çiftliğe, isteğe bağlı olarak hayvana bağlı), `Kullanicilar`.

```
Tur 1──* Irk 1──* Hayvan *──1 Ciftlik
                    │1
        ┌───────────┼────────────┐
        *           *            *
   SaglikKaydi   SutKaydi       Ilan 1──0..1 Satis *──1 Musteri
```

Ayrıntılı ER ve sınıf (UML) diyagramları: [docs/diyagramlar.md](docs/diyagramlar.md)

## Kurulum ve çalıştırma
1. Visual Studio 2026 (.NET masaüstü geliştirme) ve DevExpress 26.1 kurulu olmalıdır.
2. Repoyu klonlayın ve `AkilliCiftlik.slnx` dosyasını açın.
3. `src/AkilliCiftlik.UI/appsettings.example.json` dosyasını aynı klasöre **`appsettings.json`** adıyla kopyalayın.
4. Yapay zeka için [aistudio.google.com/apikey](https://aistudio.google.com/apikey) adresinden ücretsiz bir Gemini anahtarı alıp
   `ApiAnahtari` alanına yazın. (Alternatif: `"Saglayici": "Ollama"` ve `"Model": "llama3.2"`.)
5. `AkilliCiftlik.UI` projesini başlangıç projesi yapıp **F5** ile çalıştırın.
   Veritabanı (`AkilliCiftlik.db`) ilk çalıştırmada örnek verilerle otomatik oluşturulur.
6. Açılan ekranda yönetici hesabınızı oluşturun.

### Kurulum dosyası (setup.exe)
Şu komut tek dosyalık kurulum programını `kurulum/cikti/AkilliCiftlikSetup.exe` olarak üretir. Hedef bilgisayarda .NET veya DevExpress
kurulu olması gerekmez. Pakete API anahtarı girmez; istenirse kurulum sırasında yazılır.

```powershell
powershell -ExecutionPolicy Bypass -File kurulum\setup-olustur.ps1
```

### Masaüstüne kurma
`appsettings.json` hazırlandıktan sonra proje klasöründe şu komut uygulamayı `Kullanıcı klasörü\AkilliCiftlik` altına yayınlar
ve masaüstüne **Akıllı Çiftlik** kısayolunu koyar:

```powershell
powershell -ExecutionPolicy Bypass -File kur.ps1
```

Kod değişince komutu tekrar çalıştırmak yeterlidir; kurulu uygulamanın veritabanı korunur.

> `appsettings.json` ve veritabanı dosyası `.gitignore` ile repodan hariç tutulur; API anahtarı repoya yüklenmez.

## Proje raporu
[PDF](docs/rapor/Akilli-Ciftlik-Rapor.pdf) · [Word](docs/rapor/Akilli-Ciftlik-Rapor.docx)

## Testler
`tests/AkilliCiftlik.Tests` projesi (xUnit) doğrulama kurallarını, değer hesaplamayı ve servislerdeki iş kurallarını sınar.
Her test kendi geçici SQLite veritabanıyla çalışır, uygulamanın verisine dokunmaz.

```powershell
dotnet test
```

## Yapay zeka araçlarının kullanımı
Geliştirme sürecinde kod yazımında yapay zeka asistanından (Claude) yardım alınmıştır.
