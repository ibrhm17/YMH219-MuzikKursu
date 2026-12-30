namespace MuzikKursu.Core.Varliklar;

public class Enstruman : VarlikTemel
{
    private string _ad = "";

    public string Ad { get => _ad; set => _ad = (value ?? "").Trim(); }
    public EnstrumanKategorisi Kategori { get; set; } = EnstrumanKategorisi.Telli;

    public override IReadOnlyList<string> Dogrula() =>
        Ad.Length < 2 ? ["Enstrüman adı en az 2 harf olmalı."] : [];

    public override string ToString() => Ad;
}

public class Derslik : VarlikTemel
{
    private string _ad = "";

    public string Ad { get => _ad; set => _ad = (value ?? "").Trim(); }
    public int Kapasite { get; set; } = 1;

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (Ad.Length < 2) hatalar.Add("Derslik adı en az 2 harf olmalı.");
        if (Kapasite is < 1 or > 100) hatalar.Add("Kapasite 1 ile 100 arasında olmalı.");
        return hatalar;
    }

    public override string ToString() => Ad;
}
