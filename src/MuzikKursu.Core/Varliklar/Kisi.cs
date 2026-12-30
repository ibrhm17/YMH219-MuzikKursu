using System.Net.Mail;

namespace MuzikKursu.Core.Varliklar;

/// <summary>Öğrenci ve eğitmenin ortak bilgileri ve ortak doğrulama kuralları.</summary>
public abstract class Kisi : VarlikTemel
{
    private string _ad = "";
    private string _soyad = "";
    private string _telefon = "";
    private string? _eposta;

    public string Ad { get => _ad; set => _ad = (value ?? "").Trim(); }
    public string Soyad { get => _soyad; set => _soyad = (value ?? "").Trim(); }

    /// <summary>Hangi biçimde yazılırsa yazılsın 10 haneli olarak saklanır: 5321234567</summary>
    public string Telefon { get => _telefon; set => _telefon = TelefonuSadelestir(value); }

    public string? Eposta
    {
        get => _eposta;
        set => _eposta = string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
    }

    public bool Aktif { get; set; } = true;

    public string AdSoyad => $"{Ad} {Soyad}".Trim();

    public abstract string RolAdi { get; }

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>(base.Dogrula());
        if (Ad.Length < 2) hatalar.Add("Ad en az 2 harf olmalı.");
        if (Soyad.Length < 2) hatalar.Add("Soyad en az 2 harf olmalı.");
        if (!TelefonGecerliMi(Telefon)) hatalar.Add("Telefon 10 haneli olmalı (örnek: 532 123 45 67).");
        if (Eposta is not null && !MailAddress.TryCreate(Eposta, out _)) hatalar.Add("E-posta adresi geçerli değil.");
        return hatalar;
    }

    public override string ToString() => $"{AdSoyad} ({RolAdi})";

    protected static bool TelefonGecerliMi(string telefon) => telefon.Length == 10;

    protected static string TelefonuSadelestir(string? deger)
    {
        var rakamlar = new string((deger ?? "").Where(char.IsAsciiDigit).ToArray());
        if (rakamlar.Length == 12 && rakamlar.StartsWith("90")) return rakamlar[2..];
        if (rakamlar.Length == 11 && rakamlar.StartsWith('0')) return rakamlar[1..];
        return rakamlar;
    }
}
