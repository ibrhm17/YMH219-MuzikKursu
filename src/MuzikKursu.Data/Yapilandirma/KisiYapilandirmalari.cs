using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Data.Yapilandirma;

/// <summary>Öğrenci ve eğitmen tablolarının ortak sütunları. Kisi için ayrı tablo açılmaz.</summary>
internal abstract class KisiYapilandirmasi<T> : IEntityTypeConfiguration<T> where T : Kisi
{
    public virtual void Configure(EntityTypeBuilder<T> b)
    {
        b.Property(k => k.Ad).HasMaxLength(50).IsRequired();
        b.Property(k => k.Soyad).HasMaxLength(50).IsRequired();
        b.Property(k => k.Telefon).HasMaxLength(10).IsRequired();
        b.Property(k => k.Eposta).HasMaxLength(120);
        b.HasIndex(k => new { k.Ad, k.Soyad });
    }
}

internal sealed class OgrenciYapilandirmasi : KisiYapilandirmasi<Ogrenci>
{
    public override void Configure(EntityTypeBuilder<Ogrenci> b)
    {
        base.Configure(b);
        b.ToTable("Ogrenciler");
        b.Property(o => o.VeliAdi).HasMaxLength(100);
        b.Property(o => o.VeliTelefon).HasMaxLength(10);
        b.Property(o => o.Notlar).HasMaxLength(1000);
    }
}

internal sealed class EgitmenYapilandirmasi : KisiYapilandirmasi<Egitmen>
{
    public override void Configure(EntityTypeBuilder<Egitmen> b)
    {
        base.Configure(b);
        b.ToTable("Egitmenler");
        b.HasOne(e => e.Enstruman).WithMany().HasForeignKey(e => e.EnstrumanId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class KullaniciYapilandirmasi : IEntityTypeConfiguration<Kullanici>
{
    public void Configure(EntityTypeBuilder<Kullanici> b)
    {
        b.ToTable("Kullanicilar");
        b.Property(k => k.KullaniciAdi).HasMaxLength(30).IsRequired();
        b.Property(k => k.AdSoyad).HasMaxLength(100).IsRequired();
        b.HasIndex(k => k.KullaniciAdi).IsUnique();
    }
}
