using MuzikKursu.Core.Indirimler;
using MuzikKursu.Core.Servisler;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.Core.YapayZeka;
using MuzikKursu.Data;

namespace MuzikKursu.WinForms.Altyapi;

/// <summary>Bütün servisleri tek yerde kurar. Ekranlar ihtiyaç duyduğu servisi buradan alır.</summary>
public sealed class Uygulama
{
    private readonly HttpClient _istemci = new() { Timeout = TimeSpan.FromSeconds(90) };

    public Uygulama(Ayarlar ayarlar, string? veritabaniYolu = null)
    {
        Ayarlar = ayarlar;
        Veritabani = new Veritabani(veritabaniYolu ?? ayarlar.VeritabaniYolu);
        Veritabani.Hazirla();

        Enstrumanlar = new EnstrumanServisi(Veritabani);
        Derslikler = new DerslikServisi(Veritabani);
        Ogrenciler = new OgrenciServisi(Veritabani);
        Egitmenler = new EgitmenServisi(Veritabani);
        Kurslar = new KursServisi(Veritabani);
        Kayitlar = new KayitServisi(Veritabani, IndirimHesaplayici.Varsayilan());
        Odemeler = new OdemeServisi(Veritabani);
        Dersler = new DersServisi(Veritabani);
        Kullanicilar = new KullaniciServisi(Veritabani);
        Panel = new PanelServisi(Veritabani, Odemeler);
        Asistan = new AsistanServisi(Veritabani, Kurslar, Panel, SohbetServisiSec);
    }

    public Ayarlar Ayarlar { get; }
    public Veritabani Veritabani { get; }
    public EnstrumanServisi Enstrumanlar { get; }
    public DerslikServisi Derslikler { get; }
    public OgrenciServisi Ogrenciler { get; }
    public EgitmenServisi Egitmenler { get; }
    public KursServisi Kurslar { get; }
    public KayitServisi Kayitlar { get; }
    public OdemeServisi Odemeler { get; }
    public DersServisi Dersler { get; }
    public KullaniciServisi Kullanicilar { get; }
    public PanelServisi Panel { get; }
    public AsistanServisi Asistan { get; }

    public Kullanici? Oturum { get; set; }
    public bool YoneticiMi => Oturum?.Rol == KullaniciRolu.Yonetici;

    private ISohbetServisi SohbetServisiSec() => Ayarlar.Saglayici switch
    {
        YapayZekaSaglayicisi.Ollama => new OllamaSohbetServisi(_istemci, Ayarlar.OllamaAdresi, Ayarlar.OllamaModeli),
        _ => new GeminiSohbetServisi(_istemci, Ayarlar.GeminiAnahtari, Ayarlar.GeminiModeli)
    };
}
