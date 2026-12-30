using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;

namespace MuzikKursu.Data;

/// <summary>Bağlantıyı kurar, tabloları oluşturur ve her işlem için yeni bir iş birimi üretir.</summary>
public sealed class Veritabani : IIsBirimiFabrikasi
{
    private readonly DbContextOptions<MuzikKursuContext> _secenekler;

    public Veritabani(string dosyaYolu)
    {
        DosyaYolu = Path.GetFullPath(dosyaYolu);
        var baglanti = new SqliteConnectionStringBuilder { DataSource = DosyaYolu, ForeignKeys = true };
        _secenekler = new DbContextOptionsBuilder<MuzikKursuContext>().UseSqlite(baglanti.ConnectionString).Options;
    }

    public string DosyaYolu { get; }

    public IIsBirimi Olustur() => new IsBirimi(new MuzikKursuContext(_secenekler));

    /// <summary>Veritabanı dosyası yoksa tablolarıyla birlikte oluşturur, varsa dokunmaz.</summary>
    public void Hazirla()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            using var baglam = new MuzikKursuContext(_secenekler);
            baglam.Database.EnsureCreated();
        }
        catch (Exception hata) when (hata is SqliteException or IOException or UnauthorizedAccessException)
        {
            throw new VeriErisimIstisnasi($"Veritabanı açılamadı: {DosyaYolu}", hata);
        }
    }
}
