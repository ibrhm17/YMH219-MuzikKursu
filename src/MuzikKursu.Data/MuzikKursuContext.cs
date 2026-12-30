using Microsoft.EntityFrameworkCore;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Data;

public class MuzikKursuContext(DbContextOptions<MuzikKursuContext> secenekler) : DbContext(secenekler)
{
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Egitmen> Egitmenler => Set<Egitmen>();
    public DbSet<Enstruman> Enstrumanlar => Set<Enstruman>();
    public DbSet<Derslik> Derslikler => Set<Derslik>();
    public DbSet<Kurs> Kurslar => Set<Kurs>();
    public DbSet<Kayit> Kayitlar => Set<Kayit>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();
    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<Yoklama> Yoklamalar => Set<Yoklama>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnModelCreating(ModelBuilder model) =>
        model.ApplyConfigurationsFromAssembly(typeof(MuzikKursuContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder ayar) =>
        ayar.Properties<decimal>().HavePrecision(12, 2);
}
