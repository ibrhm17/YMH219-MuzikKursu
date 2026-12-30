namespace MuzikKursu.Core.Varliklar;

public class Ogrenci : Kisi
{
    public const int EnKucukYas = 4;

    private string _veliTelefon = "";

    public DateTime DogumTarihi { get; set; } = DateTime.Today.AddYears(-12);
    public Seviye Seviye { get; set; } = Seviye.Baslangic;
    public string? VeliAdi { get; set; }
    public string VeliTelefon { get => _veliTelefon; set => _veliTelefon = TelefonuSadelestir(value); }
    public string? Notlar { get; set; }

    public List<Kayit> Kayitlar { get; set; } = [];

    public override string RolAdi => "Öğrenci";
    public int Yas => YasHesapla(DateTime.Today);
    public bool ResitMi => Yas >= 18;

    public int YasHesapla(DateTime tarih)
    {
        var yas = tarih.Year - DogumTarihi.Year;
        return DogumTarihi.Date > tarih.Date.AddYears(-yas) ? yas - 1 : yas;
    }

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>(base.Dogrula());
        if (DogumTarihi.Date > DateTime.Today) hatalar.Add("Doğum tarihi gelecekte olamaz.");
        else if (Yas < EnKucukYas) hatalar.Add($"Öğrenci en az {EnKucukYas} yaşında olmalı.");

        if (!ResitMi && (string.IsNullOrWhiteSpace(VeliAdi) || !TelefonGecerliMi(VeliTelefon)))
            hatalar.Add("18 yaşından küçük öğrenciler için veli adı ve telefonu zorunlu.");
        return hatalar;
    }
}
