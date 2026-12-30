using System.Security.Cryptography;

namespace MuzikKursu.Core.Varliklar;

/// <summary>Programa giriş yapan personel. Parolanın kendisi hiçbir yerde tutulmaz, yalnızca tuzlu özeti saklanır.</summary>
public class Kullanici : VarlikTemel
{
    public const int EnKisaParola = 8;
    private const int Tekrar = 210_000;

    private string _kullaniciAdi = "";

    public string KullaniciAdi { get => _kullaniciAdi; set => _kullaniciAdi = (value ?? "").Trim().ToLowerInvariant(); }
    public string AdSoyad { get; set; } = "";
    public KullaniciRolu Rol { get; set; } = KullaniciRolu.Sekreter;
    public string ParolaOzeti { get; private set; } = "";
    public string ParolaTuzu { get; private set; } = "";

    public void ParolaBelirle(string parola)
    {
        if (string.IsNullOrEmpty(parola) || parola.Length < EnKisaParola)
            throw new Istisnalar.DogrulamaIstisnasi($"Parola en az {EnKisaParola} karakter olmalı.");

        var tuz = RandomNumberGenerator.GetBytes(16);
        ParolaTuzu = Convert.ToBase64String(tuz);
        ParolaOzeti = Convert.ToBase64String(OzetAl(parola, tuz));
    }

    public bool ParolaDogruMu(string parola) =>
        ParolaOzeti.Length > 0 && CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(ParolaOzeti), OzetAl(parola ?? "", Convert.FromBase64String(ParolaTuzu)));

    private static byte[] OzetAl(string parola, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(parola, tuz, Tekrar, HashAlgorithmName.SHA512, 32);

    public override IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>();
        if (KullaniciAdi.Length < 3) hatalar.Add("Kullanıcı adı en az 3 karakter olmalı.");
        if (string.IsNullOrWhiteSpace(AdSoyad)) hatalar.Add("Ad soyad boş olamaz.");
        if (ParolaOzeti.Length == 0) hatalar.Add("Parola belirlenmemiş.");
        return hatalar;
    }
}
