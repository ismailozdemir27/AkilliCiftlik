using AkilliCiftlik.Business.Services;
using AkilliCiftlik.DataAccess;
using AkilliCiftlik.DataAccess.Context;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

// Bağlantı ayarı statik olduğu için testler sırayla çalışır.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AkilliCiftlik.Tests;

/// <summary>
/// Veritabanı kullanan testlerin ortak atası. Her test geçici klasörde kendi SQLite dosyasıyla çalışır;
/// uygulamanın gerçek veritabanına dokunulmaz.
/// </summary>
public abstract class VeritabaniTesti : IDisposable
{
    private readonly string _klasor = Path.Combine(Path.GetTempPath(), "AkilliCiftlikTest_" + Guid.NewGuid().ToString("N"));
    private int _sira;

    protected VeritabaniTesti()
    {
        Directory.CreateDirectory(_klasor);
        var dosya = Path.Combine(_klasor, "test.db").Replace("\\", "/");
        File.WriteAllText(Path.Combine(_klasor, "appsettings.json"),
            $$"""{ "ConnectionStrings": { "CiftlikDb": "Data Source={{dosya}}" } }""");
        UygulamaAyarlari.Yukle(_klasor);
        using var db = new CiftlikDbContext();
        db.Database.Migrate();
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_klasor, recursive: true);
        GC.SuppressFinalize(this);
    }

    protected Hayvan YeniHayvan() => new()
    {
        KupeNo = $"TR99{++_sira:0000000000}", Ad = "Test", IrkId = 1, CiftlikId = 1,
        DogumTarihi = DateTime.Today.AddYears(-3), Agirlik = 500
    };

    protected Hayvan KayitliHayvan()
    {
        var hayvan = YeniHayvan();
        new HayvanServisi().Kaydet(hayvan);
        return hayvan;
    }

    protected static Ilan KayitliIlan(int hayvanId)
    {
        var ilan = new Ilan { HayvanId = hayvanId, Baslik = "Test ilanı", Fiyat = 100_000 };
        new IlanServisi().Kaydet(ilan);
        return ilan;
    }

    protected static Satis KayitliSatis(int ilanId)
    {
        var satis = new Satis { IlanId = ilanId, MusteriId = 1, SatisFiyati = 95_000 };
        new SatisServisi().Kaydet(satis);
        return satis;
    }

    protected static HayvanDurumu DurumuOku(int hayvanId) => new HayvanServisi().Getir(hayvanId)!.Durum;
}
