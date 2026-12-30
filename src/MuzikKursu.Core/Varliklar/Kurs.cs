namespace MuzikKursu.Core.Varliklar;

/// <summary>
/// Bütün kurs türlerinin atası. Kontenjan ve ücret hesabı türden türe değiştiği için soyuttur;
/// servisler kursun hangi tür olduğunu bilmeden bu üyeleri çağırır (çok biçimlilik).
/// </summary>
public abstract class Kurs : VarlikTemel
{
    private string _ad = "";

    public string Ad { get => _ad; set => _ad = (value ?? "").Trim(); }
    public int EnstrumanId { get; set; }
    public Enstruman? Enstruman { get; set; }
    public int EgitmenId { get; set; }
    public Egitmen? Egitmen { get; set; }
    public Seviye Seviye { get; set; } = Seviye.Baslangic;
    public int SureAy { get; set; } = 3;
    public decimal AylikUcret { get; set; }
    public bool Aktif { get; set; } = true;

    public List<Kayit> Kayitlar { get; set; } = [];
    public List<Ders> Dersler { get; set; } = [];

    public abstract string TurAdi { get; }
    public abstract int Kontenjan { get; }

    /// <summary>Öğrenciye özel indirimlerden önceki toplam kurs ücreti.</summary>
    public abstract decimal ToplamUcretHesapla();

    public int DoluYer => Kayitlar.Count(k => k.YerTutuyorMu);
    public int BosYer => Math.Max(0, Kontenjan - DoluYer);

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (Ad.Length < 3) hatalar.Add("Kurs adı en az 3 harf olmalı.");
        if (EnstrumanId <= 0) hatalar.Add("Enstrüman seçilmeli.");
        if (EgitmenId <= 0) hatalar.Add("Eğitmen seçilmeli.");
        if (SureAy is < 1 or > 24) hatalar.Add("Kurs süresi 1 ile 24 ay arasında olmalı.");
        if (AylikUcret <= 0) hatalar.Add("Aylık ücret sıfırdan büyük olmalı.");
        return hatalar;
    }

    public override string ToString() => $"{Ad} ({TurAdi})";
}

public class BireyselKurs : Kurs
{
    public override string TurAdi => "Bireysel";
    public override int Kontenjan => 1;
    public override decimal ToplamUcretHesapla() => AylikUcret * SureAy;
}

public class GrupKursu : Kurs
{
    public const int UzunDonemAy = 6;
    public const decimal UzunDonemIndirimi = 0.10m;

    public int AzamiKisi { get; set; } = 8;

    public override string TurAdi => "Grup";
    public override int Kontenjan => AzamiKisi;

    /// <summary>Altı ay ve üzeri grup kurslarında %10 uzun dönem indirimi uygulanır.</summary>
    public override decimal ToplamUcretHesapla()
    {
        var toplam = AylikUcret * SureAy;
        return SureAy >= UzunDonemAy ? toplam * (1 - UzunDonemIndirimi) : toplam;
    }

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>(base.Dogrula());
        if (AzamiKisi is < 2 or > 30) hatalar.Add("Grup kursu 2 ile 30 kişi arasında olmalı.");
        return hatalar;
    }
}
