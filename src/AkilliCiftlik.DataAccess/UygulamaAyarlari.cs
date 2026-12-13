using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace AkilliCiftlik.DataAccess;

/// <summary>
/// appsettings.json (ve varsa appsettings.Local.json) dosyasını okur.
/// Bağlantı dizesi ve API anahtarları koda gömülmez; bu dosyalar .gitignore ile repodan hariç tutulur.
/// </summary>
public static class UygulamaAyarlari
{
    private static IConfiguration? _yapilandirma;

    public static IConfiguration Yapilandirma => _yapilandirma ??= Olustur(AppContext.BaseDirectory);

    /// <summary>Design-time (migration) gibi farklı klasörden çalışılan durumlar için.</summary>
    public static void Yukle(string klasor) => _yapilandirma = Olustur(klasor);

    private static IConfiguration Olustur(string klasor) =>
        new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .Build();

    /// <summary>
    /// SQLite bağlantı dizesi. Dosya yolu göreceli verilmişse uygulamanın klasörüne göre çözülür.
    /// </summary>
    public static string BaglantiDizesi
    {
        get
        {
            var dize = Yapilandirma.GetConnectionString("CiftlikDb")
                ?? throw new InvalidOperationException(
                    "Bağlantı dizesi bulunamadı. 'appsettings.example.json' dosyasını 'appsettings.json' olarak kopyalayıp düzenleyin.");

            var kurucu = new SqliteConnectionStringBuilder(dize);
            if (!Path.IsPathRooted(kurucu.DataSource))
                kurucu.DataSource = Path.Combine(AppContext.BaseDirectory, kurucu.DataSource);
            return kurucu.ToString();
        }
    }

    public static string? Oku(string anahtar) => Yapilandirma[anahtar];
}
