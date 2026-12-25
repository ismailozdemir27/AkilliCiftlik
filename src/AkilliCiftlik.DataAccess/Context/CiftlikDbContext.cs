using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace AkilliCiftlik.DataAccess.Context;

public class CiftlikDbContext : DbContext
{
    private readonly string? _baglantiDizesi;

    public CiftlikDbContext() { }

    public CiftlikDbContext(string baglantiDizesi) => _baglantiDizesi = baglantiDizesi;

    public DbSet<Ciftlik> Ciftlikler => Set<Ciftlik>();
    public DbSet<Tur> Turler => Set<Tur>();
    public DbSet<Irk> Irklar => Set<Irk>();
    public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
    public DbSet<SaglikKaydi> SaglikKayitlari => Set<SaglikKaydi>();
    public DbSet<SutKaydi> SutKayitlari => Set<SutKaydi>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Ilan> Ilanlar => Set<Ilan>();
    public DbSet<Satis> Satislar => Set<Satis>();
    public DbSet<Gider> Giderler => Set<Gider>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite(_baglantiDizesi ?? UygulamaAyarlari.BaglantiDizesi);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CiftlikDbContext).Assembly);
        TohumVeri.Ekle(modelBuilder);
        TohumVeriEk.Ekle(modelBuilder);
        TohumGider.Ekle(modelBuilder);
    }

    /// <summary>Çok biçimlilik (override): kayıt/güncelleme tarihlerini otomatik doldurur.</summary>
    public override int SaveChanges()
    {
        var simdi = DateTime.Now;
        foreach (var giris in ChangeTracker.Entries<BaseEntity>())
        {
            if (giris.State == EntityState.Added)
                giris.Entity.OlusturmaTarihi = simdi;
            else if (giris.State == EntityState.Modified)
                giris.Entity.GuncellemeTarihi = simdi;
        }
        return base.SaveChanges();
    }
}
