using MuzikKursu.Core.Indirimler;
using MuzikKursu.Core.Servisler;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.Data;

namespace MuzikKursu.Tests;

/// <summary>Her test için geçici ve boş bir SQLite veritabanı açar, test bitince siler.</summary>
public sealed class TestOrtami : IDisposable
{
    private readonly string _dosya = Path.Combine(Path.GetTempPath(), $"muzikkursu-test-{Guid.NewGuid():N}.db");
    private int _sira;

    public TestOrtami()
    {
        Veritabani = new Veritabani(_dosya);
        Veritabani.Hazirla();
        Gitar = Kaydet(new EnstrumanServisi(Veritabani), new Enstruman { Ad = "Gitar" });
        Salon = Kaydet(new DerslikServisi(Veritabani), new Derslik { Ad = "Salon", Kapasite = 10 });
        Oda = Kaydet(new DerslikServisi(Veritabani), new Derslik { Ad = "Oda", Kapasite = 2 });
    }

    public Veritabani Veritabani { get; }
    public Enstruman Gitar { get; }
    public Derslik Salon { get; }
    public Derslik Oda { get; }

    public KayitServisi Kayitlar => new(Veritabani, IndirimHesaplayici.Varsayilan());
    public OdemeServisi Odemeler => new(Veritabani);
    public DersServisi Dersler => new(Veritabani);
    public KursServisi Kurslar => new(Veritabani);

    public Egitmen EgitmenEkle(string ad = "Deniz") => Kaydet(new EgitmenServisi(Veritabani),
        new Egitmen { Ad = ad, Soyad = "Aksoy", Telefon = "5000000100", EnstrumanId = Gitar.Id, SaatlikUcret = 400 });

    public Ogrenci OgrenciEkle(int yas = 25, string? ad = null) => Kaydet(new OgrenciServisi(Veritabani), new Ogrenci
    {
        Ad = ad ?? $"Öğrenci{++_sira}", Soyad = "Deneme", Telefon = "5000000200",
        DogumTarihi = DateTime.Today.AddYears(-yas), VeliAdi = "Veli Deneme", VeliTelefon = "5000000300"
    });

    public Kurs KursEkle(Kurs kurs, Egitmen? egitmen = null)
    {
        (kurs.Ad, kurs.EnstrumanId, kurs.EgitmenId, kurs.AylikUcret) = ("Gitar kursu", Gitar.Id, (egitmen ?? EgitmenEkle()).Id, 1000);
        return Kaydet(Kurslar, kurs);
    }

    public static T Kaydet<T>(ServisTemel<T> servis, T varlik) where T : VarlikTemel
    {
        servis.Kaydet(varlik);
        return varlik;
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        File.Delete(_dosya);
    }
}
