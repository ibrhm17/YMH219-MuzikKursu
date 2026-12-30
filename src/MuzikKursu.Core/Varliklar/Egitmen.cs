namespace MuzikKursu.Core.Varliklar;

public class Egitmen : Kisi
{
    public int EnstrumanId { get; set; }
    public Enstruman? Enstruman { get; set; }
    public decimal SaatlikUcret { get; set; }
    public DateTime IseBaslama { get; set; } = DateTime.Today;

    public List<Kurs> Kurslar { get; set; } = [];

    public override string RolAdi => "Eğitmen";

    /// <summary>Verilen derslerden yalnızca yapılmış olanların ücretini toplar.</summary>
    public decimal HakedisHesapla(IEnumerable<Ders> dersler) =>
        Math.Round(dersler.Where(d => d.Durum == DersDurumu.Yapildi)
                          .Sum(d => (decimal)d.Sure.TotalHours * SaatlikUcret), 2);

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>(base.Dogrula());
        if (EnstrumanId <= 0) hatalar.Add("Eğitmenin branşı (enstrüman) seçilmeli.");
        if (SaatlikUcret <= 0) hatalar.Add("Saatlik ücret sıfırdan büyük olmalı.");
        return hatalar;
    }
}
