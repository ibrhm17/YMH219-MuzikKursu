using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MuzikKursu.Core.YapayZeka;

namespace MuzikKursu.WinForms.Altyapi;

public enum YapayZekaSaglayicisi { Gemini, Ollama }

/// <summary>
/// Bilgisayara özel ayarlar. Repoda değil, kullanıcının AppData klasöründe tutulur;
/// API anahtarı Windows'un DPAPI özelliğiyle şifrelenir ve yalnızca aynı Windows kullanıcısı açabilir.
/// </summary>
public sealed class Ayarlar
{
    private static readonly string Klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MuzikKursu");
    private static string DosyaYolu => Path.Combine(Klasor, "ayarlar.json");

    public string VeritabaniYolu { get; set; } = Path.Combine(Klasor, "muzikkursu.db");
    public YapayZekaSaglayicisi Saglayici { get; set; } = YapayZekaSaglayicisi.Gemini;
    public string GeminiModeli { get; set; } = GeminiSohbetServisi.VarsayilanModel;
    public string OllamaAdresi { get; set; } = OllamaSohbetServisi.VarsayilanAdres;
    public string OllamaModeli { get; set; } = OllamaSohbetServisi.VarsayilanModel;
    public string? SifreliGeminiAnahtari { get; set; }

    /// <summary>Ayarlarda anahtar yoksa GEMINI_API_KEY ortam değişkenine bakılır.</summary>
    [JsonIgnore]
    public string GeminiAnahtari
    {
        get => Coz(SifreliGeminiAnahtari) ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "";
        set => SifreliGeminiAnahtari = string.IsNullOrWhiteSpace(value) ? null
            : Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(value.Trim()), null, DataProtectionScope.CurrentUser));
    }

    public static Ayarlar Yukle()
    {
        try
        {
            return File.Exists(DosyaYolu) ? JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(DosyaYolu)) ?? new Ayarlar() : new Ayarlar();
        }
        catch (Exception hata) when (hata is JsonException or IOException or UnauthorizedAccessException)
        {
            return new Ayarlar(); // bozuk ayar dosyası programın açılmasını engellemesin
        }
    }

    public void Kaydet()
    {
        Directory.CreateDirectory(Klasor);
        File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string? Coz(string? sifreli)
    {
        if (string.IsNullOrEmpty(sifreli)) return null;
        try { return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(sifreli), null, DataProtectionScope.CurrentUser)); }
        catch (Exception hata) when (hata is CryptographicException or FormatException) { return null; }
    }
}
