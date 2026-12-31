using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MuzikKursu.Core.Istisnalar;

namespace MuzikKursu.Core.YapayZeka;

public record SohbetMesaji(bool KullanicidanMi, string Metin);

/// <summary>Asistanın konuştuğu yapay zeka modeli. Ekranlar hangi servisin kullanıldığını bilmez.</summary>
public interface ISohbetServisi
{
    string Ad { get; }

    /// <param name="yonerge">Modele rolünü ve kurs bilgilerini anlatan metin.</param>
    /// <param name="mesajlar">Eskiden yeniye konuşma; sonuncusu kullanıcının yeni mesajı.</param>
    Task<string> YanitAlAsync(string yonerge, IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default);
}

/// <summary>
/// HTTP ile çalışan servislerin ortak akışı: isteği gönder, hatayı Türkçe mesaja çevir, yanıtı çöz.
/// Alt sınıflar yalnızca kendi istek ve yanıt biçimlerini yazar.
/// </summary>
public abstract class HttpSohbetServisi(HttpClient istemci) : ISohbetServisi
{
    public abstract string Ad { get; }

    protected abstract HttpRequestMessage IstekHazirla(string yonerge, IReadOnlyList<SohbetMesaji> mesajlar);
    protected abstract string? YanitiCoz(JsonElement kok);
    protected abstract string BaglantiHatasi { get; }
    protected virtual string DurumHatasi(HttpStatusCode kod) => $"{Ad} isteği başarısız oldu (HTTP {(int)kod}).";

    public async Task<string> YanitAlAsync(string yonerge, IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default)
    {
        try
        {
            using var istek = IstekHazirla(yonerge, mesajlar);
            using var yanit = await istemci.SendAsync(istek, iptal).ConfigureAwait(false);
            if (!yanit.IsSuccessStatusCode) throw new YapayZekaIstisnasi(DurumHatasi(yanit.StatusCode));

            var json = await yanit.Content.ReadFromJsonAsync<JsonElement>(iptal).ConfigureAwait(false);
            var metin = YanitiCoz(json);
            return string.IsNullOrWhiteSpace(metin)
                ? throw new YapayZekaIstisnasi($"{Ad} boş yanıt verdi. Soruyu farklı biçimde sorun.")
                : metin.Trim();
        }
        catch (HttpRequestException hata) { throw new YapayZekaIstisnasi(BaglantiHatasi, hata); }
        catch (JsonException hata) { throw new YapayZekaIstisnasi($"{Ad} yanıtı okunamadı.", hata); }
        catch (OperationCanceledException hata) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaIstisnasi($"{Ad} zamanında yanıt vermedi.", hata);
        }
    }
}

/// <summary>Google Gemini (bulut). API anahtarı Google AI Studio'dan alınır.</summary>
public sealed class GeminiSohbetServisi(HttpClient istemci, string apiAnahtari, string model) : HttpSohbetServisi(istemci)
{
    public const string VarsayilanModel = "gemini-flash-latest";

    public override string Ad => "Gemini";
    protected override string BaglantiHatasi => "Gemini servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.";

    protected override HttpRequestMessage IstekHazirla(string yonerge, IReadOnlyList<SohbetMesaji> mesajlar)
    {
        if (string.IsNullOrWhiteSpace(apiAnahtari))
            throw new YapayZekaIstisnasi("Gemini API anahtarı girilmemiş. Ayarlar ekranından ekleyin.");

        var istek = new HttpRequestMessage(HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent")
        {
            Content = JsonContent.Create(new
            {
                system_instruction = new { parts = new[] { new { text = yonerge } } },
                contents = mesajlar.Select(m => new
                {
                    role = m.KullanicidanMi ? "user" : "model",
                    parts = new[] { new { text = m.Metin } }
                })
            })
        };
        istek.Headers.Add("x-goog-api-key", apiAnahtari.Trim());
        return istek;
    }

    protected override string? YanitiCoz(JsonElement kok)
    {
        if (!kok.TryGetProperty("candidates", out var adaylar) || adaylar.GetArrayLength() == 0 ||
            !adaylar[0].TryGetProperty("content", out var icerik) || !icerik.TryGetProperty("parts", out var parcalar)) return null;

        return string.Concat(parcalar.EnumerateArray()
            .Select(p => p.TryGetProperty("text", out var metin) ? metin.GetString() : null));
    }

    protected override string DurumHatasi(HttpStatusCode kod) => kod switch
    {
        HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
            "Gemini isteği reddetti. Ayarlar ekranındaki API anahtarını kontrol edin.",
        HttpStatusCode.NotFound => $"\"{model}\" adında bir Gemini modeli bulunamadı. Ayarlar ekranından model adını düzeltin.",
        HttpStatusCode.TooManyRequests => "Gemini kullanım sınırına ulaşıldı. Biraz bekleyip yeniden deneyin.",
        _ => base.DurumHatasi(kod)
    };
}

/// <summary>Ollama (yerel). Model bu bilgisayarda çalışır, veri dışarı çıkmaz.</summary>
public sealed class OllamaSohbetServisi(HttpClient istemci, string adres, string model) : HttpSohbetServisi(istemci)
{
    public const string VarsayilanAdres = "http://localhost:11434";
    public const string VarsayilanModel = "gemma3:4b";

    public override string Ad => "Ollama";
    protected override string BaglantiHatasi => $"Ollama'ya ulaşılamadı ({adres}). Programın açık olduğundan emin olun.";

    protected override HttpRequestMessage IstekHazirla(string yonerge, IReadOnlyList<SohbetMesaji> mesajlar)
    {
        if (!Uri.TryCreate(adres.TrimEnd('/') + "/api/chat", UriKind.Absolute, out var hedef))
            throw new YapayZekaIstisnasi("Ollama adresi geçerli değil. Ayarlar ekranından düzeltin.");

        var tumMesajlar = mesajlar
            .Select(m => new { role = m.KullanicidanMi ? "user" : "assistant", content = m.Metin })
            .Prepend(new { role = "system", content = yonerge });
        return new HttpRequestMessage(HttpMethod.Post, hedef)
        {
            // Sıcaklık 0: model yaratıcı davranmaz, verilen kurs bilgisine bağlı kalır.
            Content = JsonContent.Create(new { model, messages = tumMesajlar, stream = false, options = new { temperature = 0 } })
        };
    }

    protected override string? YanitiCoz(JsonElement kok) =>
        kok.TryGetProperty("message", out var mesaj) && mesaj.TryGetProperty("content", out var icerik) ? icerik.GetString() : null;

    protected override string DurumHatasi(HttpStatusCode kod) => kod == HttpStatusCode.NotFound
        ? $"\"{model}\" modeli bu bilgisayarda yok. Önce \"ollama pull {model}\" komutunu çalıştırın."
        : base.DurumHatasi(kod);
}
