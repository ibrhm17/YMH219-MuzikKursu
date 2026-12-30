namespace MuzikKursu.Core.Varliklar;

public class Odeme : VarlikTemel
{
    public int KayitId { get; set; }
    public Kayit? Kayit { get; set; }
    public decimal Tutar { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public OdemeYontemi Yontem { get; set; } = OdemeYontemi.Nakit;
    public string? Aciklama { get; set; }

    public string MakbuzNo => $"MK-{Tarih:yyyyMM}-{Id:D5}";

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (KayitId <= 0) hatalar.Add("Ödemenin yapılacağı kurs kaydı seçilmeli.");
        if (Tutar <= 0) hatalar.Add("Tutar sıfırdan büyük olmalı.");
        if (decimal.Round(Tutar, 2) != Tutar) hatalar.Add("Tutar en fazla iki ondalık basamak içerebilir.");
        return hatalar;
    }
}
