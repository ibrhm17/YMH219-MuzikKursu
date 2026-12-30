namespace MuzikKursu.Core.Varliklar;

public class Ders : VarlikTemel
{
    public static readonly TimeSpan Acilis = new(8, 0, 0);
    public static readonly TimeSpan Kapanis = new(22, 0, 0);

    public int KursId { get; set; }
    public Kurs? Kurs { get; set; }
    public int DerslikId { get; set; }
    public Derslik? Derslik { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public DersDurumu Durum { get; set; } = DersDurumu.Planlandi;
    public string? Konu { get; set; }

    public List<Yoklama> Yoklamalar { get; set; } = [];

    public TimeSpan Sure => Bitis - Baslangic;

    /// <summary>Biri biterken diğeri başlıyorsa çakışma sayılmaz.</summary>
    public bool CakisiyorMu(Ders diger) =>
        Durum != DersDurumu.Iptal && diger.Durum != DersDurumu.Iptal &&
        Baslangic < diger.Bitis && diger.Baslangic < Bitis;

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (KursId <= 0) hatalar.Add("Kurs seçilmeli.");
        if (DerslikId <= 0) hatalar.Add("Derslik seçilmeli.");
        if (Bitis <= Baslangic) hatalar.Add("Bitiş saati başlangıçtan sonra olmalı.");
        else if (Baslangic.Date != Bitis.Date || Baslangic.TimeOfDay < Acilis || Bitis.TimeOfDay > Kapanis)
            hatalar.Add($"Ders aynı gün içinde, {Acilis:hh\\:mm} ile {Kapanis:hh\\:mm} arasında olmalı.");
        return hatalar;
    }
}

public class Yoklama : VarlikTemel
{
    public int DersId { get; set; }
    public Ders? Ders { get; set; }
    public int OgrenciId { get; set; }
    public Ogrenci? Ogrenci { get; set; }
    public bool Katildi { get; set; }
    public string? GelisimNotu { get; set; }
}
