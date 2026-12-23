using System.Globalization;
using AkilliCiftlik.DataAccess.Context;
using AkilliCiftlik.UI.Ortak;
using Microsoft.EntityFrameworkCore;

namespace AkilliCiftlik.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Tarih, para birimi (₺) ve sayı biçimleri Türkçe gösterilsin.
        var tr = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = tr;
        CultureInfo.DefaultThreadCurrentUICulture = tr;

        ApplicationConfiguration.Initialize();
        Tema.Baslat();

        // Yakalanmamış hatalar uygulamayı çökertmek yerine kullanıcıya gösterilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);

        if (!VeritabaniniHazirla()) return;

        Application.Run(new AnaForm());
    }

    /// <summary>Veritabanı yoksa oluşturur, varsa bekleyen migration'ları uygular.</summary>
    private static bool VeritabaniniHazirla()
    {
        try
        {
            using var db = new CiftlikDbContext();
            db.Database.Migrate();
            return true;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(new Exception("Veritabanına bağlanılamadı. appsettings.json dosyasını kontrol edin.\n\n" + ex.Message));
            return false;
        }
    }
}
