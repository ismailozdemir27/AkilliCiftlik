using AkilliCiftlik.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkilliCiftlik.DataAccess.Configurations;

// Her tablonun kuralları ayrı bir IEntityTypeConfiguration sınıfında tanımlanır (Fluent API).

public class CiftlikYapilandirma : IEntityTypeConfiguration<Ciftlik>
{
    public void Configure(EntityTypeBuilder<Ciftlik> b)
    {
        b.ToTable("Ciftlikler");
        b.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        b.Property(x => x.Il).HasMaxLength(50).IsRequired();
        b.Property(x => x.Ilce).HasMaxLength(50);
        b.Property(x => x.Adres).HasMaxLength(250);
        b.Property(x => x.Telefon).HasMaxLength(20);
    }
}

public class TurYapilandirma : IEntityTypeConfiguration<Tur>
{
    public void Configure(EntityTypeBuilder<Tur> b)
    {
        b.ToTable("Turler");
        b.Property(x => x.Ad).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.Ad).IsUnique();
    }
}

public class IrkYapilandirma : IEntityTypeConfiguration<Irk>
{
    public void Configure(EntityTypeBuilder<Irk> b)
    {
        b.ToTable("Irklar");
        b.Property(x => x.Ad).HasMaxLength(50).IsRequired();
        b.HasOne(x => x.Tur).WithMany(t => t.Irklar).HasForeignKey(x => x.TurId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class HayvanYapilandirma : IEntityTypeConfiguration<Hayvan>
{
    public void Configure(EntityTypeBuilder<Hayvan> b)
    {
        b.ToTable("Hayvanlar");
        b.Property(x => x.KupeNo).HasMaxLength(20).IsRequired();
        b.HasIndex(x => x.KupeNo).IsUnique();
        b.Property(x => x.Ad).HasMaxLength(50);
        b.Property(x => x.Notlar).HasMaxLength(500);
        b.Property(x => x.Agirlik).HasPrecision(8, 2);
        b.Ignore(x => x.YasAy);

        b.HasOne(x => x.Irk).WithMany(i => i.Hayvanlar).HasForeignKey(x => x.IrkId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Ciftlik).WithMany(c => c.Hayvanlar).HasForeignKey(x => x.CiftlikId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class SaglikKaydiYapilandirma : IEntityTypeConfiguration<SaglikKaydi>
{
    public void Configure(EntityTypeBuilder<SaglikKaydi> b)
    {
        b.ToTable("SaglikKayitlari");
        b.Property(x => x.Aciklama).HasMaxLength(500).IsRequired();
        b.Property(x => x.Veteriner).HasMaxLength(100);
        b.Property(x => x.Maliyet).HasPrecision(10, 2);
        b.HasOne(x => x.Hayvan).WithMany(h => h.SaglikKayitlari).HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class SutKaydiYapilandirma : IEntityTypeConfiguration<SutKaydi>
{
    public void Configure(EntityTypeBuilder<SutKaydi> b)
    {
        b.ToTable("SutKayitlari");
        b.Property(x => x.MiktarLitre).HasPrecision(6, 2);
        b.HasIndex(x => new { x.HayvanId, x.Tarih }).IsUnique(); // aynı hayvana aynı gün tek kayıt
        b.HasOne(x => x.Hayvan).WithMany(h => h.SutKayitlari).HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class MusteriYapilandirma : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> b)
    {
        b.ToTable("Musteriler");
        b.Property(x => x.AdSoyad).HasMaxLength(100).IsRequired();
        b.Property(x => x.Telefon).HasMaxLength(20).IsRequired();
        b.Property(x => x.Eposta).HasMaxLength(100);
        b.Property(x => x.Il).HasMaxLength(50);
    }
}

public class IlanYapilandirma : IEntityTypeConfiguration<Ilan>
{
    public void Configure(EntityTypeBuilder<Ilan> b)
    {
        b.ToTable("Ilanlar");
        b.Property(x => x.Baslik).HasMaxLength(150).IsRequired();
        b.Property(x => x.Aciklama).HasMaxLength(2000);
        b.Property(x => x.Fiyat).HasPrecision(12, 2);
        b.HasOne(x => x.Hayvan).WithMany(h => h.Ilanlar).HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class SatisYapilandirma : IEntityTypeConfiguration<Satis>
{
    public void Configure(EntityTypeBuilder<Satis> b)
    {
        b.ToTable("Satislar");
        b.Property(x => x.SatisFiyati).HasPrecision(12, 2);
        // Bir ilan yalnızca bir kez satılabilir (1-1 ilişki).
        b.HasOne(x => x.Ilan).WithOne(i => i.Satis).HasForeignKey<Satis>(x => x.IlanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Musteri).WithMany(m => m.Satislar).HasForeignKey(x => x.MusteriId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class GiderYapilandirma : IEntityTypeConfiguration<Gider>
{
    public void Configure(EntityTypeBuilder<Gider> b)
    {
        b.ToTable("Giderler");
        b.Property(x => x.Aciklama).HasMaxLength(250);
        b.Property(x => x.Tutar).HasPrecision(12, 2);
        b.HasOne(x => x.Ciftlik).WithMany().HasForeignKey(x => x.CiftlikId).OnDelete(DeleteBehavior.Restrict);
        // Hayvan isteğe bağlıdır: boşsa gider çiftliğin geneline aittir.
        b.HasOne(x => x.Hayvan).WithMany().HasForeignKey(x => x.HayvanId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class KullaniciYapilandirma : IEntityTypeConfiguration<Kullanici>
{
    public void Configure(EntityTypeBuilder<Kullanici> b)
    {
        b.ToTable("Kullanicilar");
        b.Property(x => x.KullaniciAdi).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.KullaniciAdi).IsUnique();
        b.Property(x => x.AdSoyad).HasMaxLength(100).IsRequired();
        b.Property(x => x.SifreOzeti).HasMaxLength(200).IsRequired();
        b.Property(x => x.KurtarmaOzeti).HasMaxLength(200);
    }
}
