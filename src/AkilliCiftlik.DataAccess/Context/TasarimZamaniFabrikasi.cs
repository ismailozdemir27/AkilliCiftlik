using Microsoft.EntityFrameworkCore.Design;

namespace AkilliCiftlik.DataAccess.Context;

/// <summary>"dotnet ef migrations" komutlarının ayar dosyasını UI projesinden okuması için.</summary>
public class TasarimZamaniFabrikasi : IDesignTimeDbContextFactory<CiftlikDbContext>
{
    public CiftlikDbContext CreateDbContext(string[] args)
    {
        var uiKlasoru = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "AkilliCiftlik.UI"));
        UygulamaAyarlari.Yukle(Directory.Exists(uiKlasoru) ? uiKlasoru : Directory.GetCurrentDirectory());
        return new CiftlikDbContext();
    }
}
