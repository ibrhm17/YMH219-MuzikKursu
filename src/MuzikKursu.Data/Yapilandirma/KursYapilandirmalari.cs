using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Data.Yapilandirma;

internal sealed class EnstrumanYapilandirmasi : IEntityTypeConfiguration<Enstruman>
{
    public void Configure(EntityTypeBuilder<Enstruman> b)
    {
        b.ToTable("Enstrumanlar");
        b.Property(e => e.Ad).HasMaxLength(50).IsRequired();
        b.HasIndex(e => e.Ad).IsUnique();
    }
}

internal sealed class DerslikYapilandirmasi : IEntityTypeConfiguration<Derslik>
{
    public void Configure(EntityTypeBuilder<Derslik> b)
    {
        b.ToTable("Derslikler");
        b.Property(d => d.Ad).HasMaxLength(50).IsRequired();
        b.HasIndex(d => d.Ad).IsUnique();
    }
}

/// <summary>Bireysel ve grup kursları tek tabloda tutulur; türü "KursTuru" sütunu belirler (TPH).</summary>
internal sealed class KursYapilandirmasi : IEntityTypeConfiguration<Kurs>
{
    public void Configure(EntityTypeBuilder<Kurs> b)
    {
        b.ToTable("Kurslar");
        b.HasDiscriminator<string>("KursTuru")
            .HasValue<BireyselKurs>("Bireysel")
            .HasValue<GrupKursu>("Grup");
        b.Property<string>("KursTuru").HasMaxLength(20);
        b.Property(k => k.Ad).HasMaxLength(100).IsRequired();
        b.HasOne(k => k.Enstruman).WithMany().HasForeignKey(k => k.EnstrumanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(k => k.Egitmen).WithMany(e => e.Kurslar).HasForeignKey(k => k.EgitmenId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class KayitYapilandirmasi : IEntityTypeConfiguration<Kayit>
{
    public void Configure(EntityTypeBuilder<Kayit> b)
    {
        b.ToTable("Kayitlar");
        b.Property(k => k.IndirimOrani).HasPrecision(4, 2);
        b.Property(k => k.IndirimAciklamasi).HasMaxLength(100);
        b.HasOne(k => k.Ogrenci).WithMany(o => o.Kayitlar).HasForeignKey(k => k.OgrenciId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(k => k.Kurs).WithMany(k => k.Kayitlar).HasForeignKey(k => k.KursId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(k => new { k.KursId, k.Durum });
    }
}

internal sealed class OdemeYapilandirmasi : IEntityTypeConfiguration<Odeme>
{
    public void Configure(EntityTypeBuilder<Odeme> b)
    {
        b.ToTable("Odemeler");
        b.Property(o => o.Aciklama).HasMaxLength(250);
        b.HasOne(o => o.Kayit).WithMany(k => k.Odemeler).HasForeignKey(o => o.KayitId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(o => o.Tarih);
    }
}

internal sealed class DersYapilandirmasi : IEntityTypeConfiguration<Ders>
{
    public void Configure(EntityTypeBuilder<Ders> b)
    {
        b.ToTable("Dersler");
        b.Property(d => d.Konu).HasMaxLength(200);
        b.HasOne(d => d.Kurs).WithMany(k => k.Dersler).HasForeignKey(d => d.KursId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(d => d.Derslik).WithMany().HasForeignKey(d => d.DerslikId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(d => new { d.Baslangic, d.Bitis });
    }
}

internal sealed class YoklamaYapilandirmasi : IEntityTypeConfiguration<Yoklama>
{
    public void Configure(EntityTypeBuilder<Yoklama> b)
    {
        b.ToTable("Yoklamalar");
        b.Property(y => y.GelisimNotu).HasMaxLength(500);
        b.HasOne(y => y.Ders).WithMany(d => d.Yoklamalar).HasForeignKey(y => y.DersId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(y => y.Ogrenci).WithMany().HasForeignKey(y => y.OgrenciId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(y => new { y.DersId, y.OgrenciId }).IsUnique();
    }
}
