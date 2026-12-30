using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Indirimler;

/// <summary>Yeni bir indirim türü eklemek için bu arayüzü uygulayan bir sınıf yazmak yeterlidir.</summary>
public interface IIndirimKurali
{
    string Aciklama { get; }

    /// <returns>0 ile 1 arasında oran. Kural geçerli değilse 0.</returns>
    decimal OranHesapla(Ogrenci ogrenci, Kurs kurs, DateTime tarih);
}

/// <summary>Hâlihazırda aktif kaydı olan öğrenci ikinci kursunda %15 indirim alır.</summary>
public sealed class IkinciKursIndirimi : IIndirimKurali
{
    public string Aciklama => "İkinci kurs indirimi";
    public decimal OranHesapla(Ogrenci ogrenci, Kurs kurs, DateTime tarih) =>
        ogrenci.Kayitlar.Any(k => k.Durum == KayitDurumu.Aktif) ? 0.15m : 0;
}

/// <summary>12 yaş ve altındaki öğrenciler %10 indirim alır.</summary>
public sealed class CocukIndirimi : IIndirimKurali
{
    public string Aciklama => "Çocuk indirimi";
    public decimal OranHesapla(Ogrenci ogrenci, Kurs kurs, DateTime tarih) =>
        ogrenci.YasHesapla(tarih) <= 12 ? 0.10m : 0;
}

/// <summary>Uygun kurallar arasından öğrenci için en avantajlı olanı seçer. İndirimler birleştirilmez.</summary>
public sealed class IndirimHesaplayici(IEnumerable<IIndirimKurali> kurallar)
{
    private readonly List<IIndirimKurali> _kurallar = [.. kurallar];

    public static IndirimHesaplayici Varsayilan() => new([new IkinciKursIndirimi(), new CocukIndirimi()]);

    public (decimal Oran, string? Aciklama) EnIyisi(Ogrenci ogrenci, Kurs kurs, DateTime tarih)
    {
        var enIyi = _kurallar
            .Select(k => (Oran: k.OranHesapla(ogrenci, kurs, tarih), k.Aciklama))
            .Where(s => s.Oran > 0)
            .OrderByDescending(s => s.Oran)
            .FirstOrDefault();
        return enIyi.Oran > 0 ? (enIyi.Oran, enIyi.Aciklama) : (0, null);
    }
}
