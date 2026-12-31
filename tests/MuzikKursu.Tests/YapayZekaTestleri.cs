using System.Net;
using System.Text;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Servisler;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.Core.YapayZeka;

namespace MuzikKursu.Tests;

public sealed class YapayZekaTestleri
{
    [Fact]
    public async Task Gemini_istegi_ve_yaniti()
    {
        var sahte = new SahteSunucu(HttpStatusCode.OK, """{"candidates":[{"content":{"parts":[{"text":"Merhaba "},{"text":"kursa"}]}}]}""");
        var servis = new GeminiSohbetServisi(new HttpClient(sahte), "sahte-anahtar", "deneme-model");

        Assert.Equal("Merhaba kursa", await servis.YanitAlAsync("yönerge", [new(true, "Selam")]));
        Assert.EndsWith("/models/deneme-model:generateContent", sahte.Adres);
        Assert.DoesNotContain("sahte-anahtar", sahte.Adres);
        Assert.Contains("system_instruction", sahte.Govde);
    }

    [Fact]
    public async Task Ollama_istegi_ve_yaniti()
    {
        var sahte = new SahteSunucu(HttpStatusCode.OK, """{"message":{"role":"assistant","content":"Selam"}}""");
        var servis = new OllamaSohbetServisi(new HttpClient(sahte), "http://localhost:11434/", "model");

        Assert.Equal("Selam", await servis.YanitAlAsync("yönerge", [new(true, "Selam")]));
        Assert.Equal("http://localhost:11434/api/chat", sahte.Adres);
        Assert.Contains("\"temperature\":0", sahte.Govde);
    }

    [Fact]
    public void Dolu_ve_acik_kurslar_modele_ayri_listelerde_verilir()
    {
        using var ortam = new TestOrtami();
        var dolu = ortam.KursEkle(new BireyselKurs());
        ortam.KursEkle(new GrupKursu { AzamiKisi = 4 });
        ortam.Kayitlar.KayitYap(ortam.OgrenciEkle().Id, dolu.Id, DateTime.Today);
        var asistan = new AsistanServisi(ortam.Veritabani, ortam.Kurslar, new PanelServisi(ortam.Veritabani, ortam.Odemeler), () => new CasusSohbet());

        var bolumler = asistan.GenelYonerge().Split("DOLU KURSLAR");
        Assert.Contains("grup", bolumler[0]);
        Assert.Contains("4 boş yer", bolumler[0]);
        Assert.DoesNotContain("bireysel", bolumler[0]);
        Assert.Contains("bireysel", bolumler[1]);
    }

    [Fact]
    public async Task Hatalar_anlasilir_mesaja_cevrilir()
    {
        var anahtarsiz = new GeminiSohbetServisi(new HttpClient(new SahteSunucu(HttpStatusCode.OK, "{}")), "", "m");
        Assert.Contains("anahtarı girilmemiş", (await Assert.ThrowsAsync<YapayZekaIstisnasi>(() => anahtarsiz.YanitAlAsync("", []))).Message);

        var sinirda = new GeminiSohbetServisi(new HttpClient(new SahteSunucu(HttpStatusCode.TooManyRequests, "{}")), "a", "m");
        Assert.Contains("sınırına", (await Assert.ThrowsAsync<YapayZekaIstisnasi>(() => sinirda.YanitAlAsync("", []))).Message);
    }

    [Fact]
    public async Task Kisisel_veri_modele_gonderilmez()
    {
        using var ortam = new TestOrtami();
        var ogrenci = ortam.OgrenciEkle(ad: "Gizliad");
        ortam.KursEkle(new GrupKursu());
        var casus = new CasusSohbet();
        var asistan = new AsistanServisi(ortam.Veritabani, ortam.Kurslar, new PanelServisi(ortam.Veritabani, ortam.Odemeler), () => casus);

        await asistan.SorAsync("Hangi kurslar var?");
        await asistan.KursOnerAsync(ogrenci.Id, "akşam saatleri");

        Assert.Contains("Gitar kursu", casus.Gonderilen);
        foreach (var gizli in new[] { "Gizliad", "Deneme", ogrenci.Telefon, ogrenci.VeliTelefon })
            Assert.DoesNotContain(gizli, casus.Gonderilen);
    }

    private sealed class CasusSohbet : ISohbetServisi
    {
        public string Gonderilen { get; private set; } = "";
        public string Ad => "Casus";
        public Task<string> YanitAlAsync(string yonerge, IReadOnlyList<SohbetMesaji> mesajlar, CancellationToken iptal = default)
        {
            Gonderilen += yonerge + string.Join('\n', mesajlar.Select(m => m.Metin));
            return Task.FromResult("tamam");
        }
    }

    private sealed class SahteSunucu(HttpStatusCode kod, string yanit) : HttpMessageHandler
    {
        public string Adres { get; private set; } = "";
        public string Govde { get; private set; } = "";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            Adres = istek.RequestUri!.ToString();
            Govde = await istek.Content!.ReadAsStringAsync(iptal);
            return new HttpResponseMessage(kod) { Content = new StringContent(yanit, Encoding.UTF8, "application/json") };
        }
    }
}
