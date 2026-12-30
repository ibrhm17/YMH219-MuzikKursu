using System.Globalization;
using System.Text;
using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Servisler;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.YapayZeka;

/// <summary>
/// Kurs verisini yapay zeka modeline anlatır ve konuşmayı yürütür.
/// Kişisel veri modele gönderilmez: ad, telefon, e-posta ve veli bilgisi hiçbir isteğe eklenmez.
/// </summary>
public class AsistanServisi(IIsBirimiFabrikasi fabrika, KursServisi kurslar, PanelServisi panel, Func<ISohbetServisi> servisSec)
{
    private const int HatirlananMesaj = 12;
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private readonly List<SohbetMesaji> _gecmis = [];

    public string ServisAdi => servisSec().Ad;

    /// <summary>Serbest soru. Önceki mesajları hatırlar.</summary>
    public async Task<string> SorAsync(string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru)) throw new DogrulamaIstisnasi("Bir soru yazın.");

        var mesajlar = _gecmis.TakeLast(HatirlananMesaj).Append(new SohbetMesaji(true, soru.Trim())).ToList();
        var yanit = await servisSec().YanitAlAsync(GenelYonerge(), mesajlar, iptal);

        // Yalnızca yanıt gelirse hatırlanır; hata olursa kullanıcı aynı soruyu temiz bir geçmişle yineleyebilir.
        _gecmis.Add(mesajlar[^1]);
        _gecmis.Add(new SohbetMesaji(false, yanit));
        return yanit;
    }

    public void YeniSohbet() => _gecmis.Clear();

    /// <summary>Öğrencinin yaşına, seviyesine ve geçmişine göre açık kurslardan öneri ister.</summary>
    public Task<string> KursOnerAsync(int ogrenciId, string istekler, CancellationToken iptal = default)
    {
        using var birim = fabrika.Olustur();
        var ogrenci = birim.Depo<Ogrenci>().Bul(ogrenciId, "Kayitlar.Kurs") ?? throw new KayitBulunamadiIstisnasi("Öğrenci", ogrenciId);
        var aldiklari = ogrenci.Kayitlar.Where(k => k.Durum != KayitDurumu.Iptal).Select(k => k.Kurs!.Ad).ToList();

        var soru = $"""
            Bir öğrenciye en uygun en fazla iki kursu öner ve nedenini kısaca yaz.
            Yaş: {ogrenci.Yas}, seviye: {ogrenci.Seviye.Metin()}
            Şu ana kadar aldığı kurslar: {(aldiklari.Count == 0 ? "yok" : string.Join(", ", aldiklari))}
            Öğrencinin isteği: {(string.IsNullOrWhiteSpace(istekler) ? "belirtilmedi" : istekler.Trim())}
            Yalnızca listedeki, boş yeri olan kursları öner. Uygun kurs yoksa bunu söyle.
            """;
        return servisSec().YanitAlAsync(GenelYonerge(), [new SohbetMesaji(true, soru)], iptal);
    }

    /// <summary>Derslerdeki kısa eğitmen notlarını ve devam durumunu veliye okunacak bir özete çevirir.</summary>
    public Task<string> GelisimOzetiAsync(int ogrenciId, CancellationToken iptal = default)
    {
        using var birim = fabrika.Olustur();
        var yoklamalar = birim.Depo<Yoklama>().Listele(y => y.OgrenciId == ogrenciId, "Ders.Kurs")
            .OrderBy(y => y.Ders!.Baslangic).ToList();
        if (yoklamalar.Count == 0) throw new IsKuraliIstisnasi("Bu öğrencinin henüz yoklaması yok, özet çıkarılamaz.");

        var satirlar = new StringBuilder();
        foreach (var y in yoklamalar)
            satirlar.AppendLine($"- {y.Ders!.Baslangic:dd.MM.yyyy}, {y.Ders.Kurs!.Ad}: {(y.Katildi ? "katıldı" : "gelmedi")}{(y.GelisimNotu is null ? "" : $", not: {y.GelisimNotu}")}");

        const string yonerge = "Bir müzik kursunda çalışan yardımcısın. Eğitmen notlarından veliye okunacak, nazik ve somut bir " +
            "gelişim özeti yazarsın. En fazla 120 kelime kullan. Notlarda olmayan bilgi ekleme. Öğrenciden \"öğrencimiz\" diye söz et. Düz metin yaz.";
        return servisSec().YanitAlAsync(yonerge, [new SohbetMesaji(true, $"Ders kayıtları:\n{satirlar}")], iptal);
    }

    /// <summary>Modelin uydurmaması için güncel kurs listesi ve toplam sayılar her soruda yeniden verilir.</summary>
    public string GenelYonerge()
    {
        var ozet = panel.OzetGetir();
        var metin = new StringBuilder("""
            Bir müzik kursunun yönetim programındaki yardımcı asistansın. Kurs personelinin sorularını Türkçe, kısa ve net yanıtla.
            Kurslar, ücretler ve sayılar için yalnızca aşağıdaki bilgileri kullan. Bilgi burada yoksa bilmediğini söyle, tahmin etme.
            Müzik ve enstrümanlarla ilgili genel sorulara kendi bilginle yanıt verebilirsin. Düz metin yaz, Markdown kullanma.

            KURSLAR
            """);
        metin.AppendLine();
        foreach (var k in kurslar.Listele().Where(k => k.Aktif))
            metin.AppendLine(string.Create(Turkce,
                $"- {k.Ad}: {k.Enstruman!.Ad}, {k.TurAdi.ToLower(Turkce)}, {k.Seviye.Metin().ToLower(Turkce)} seviye, {k.SureAy} ay, aylık {k.AylikUcret:N0} TL, toplam {k.ToplamUcretHesapla():N0} TL, boş yer {k.BosYer}/{k.Kontenjan}"));

        metin.AppendLine().AppendLine("GENEL DURUM");
        metin.AppendLine(string.Create(Turkce, $"- Aktif öğrenci: {ozet.AktifOgrenci}, bugünkü ders: {ozet.BugunkuDers}, derslere katılım: %{ozet.DevamOrani * 100:N0}"));
        metin.AppendLine(string.Create(Turkce, $"- Bu ay tahsil edilen: {ozet.BuAyGelir:N0} TL, geciken taksit toplamı: {ozet.GecikenToplam:N0} TL"));
        metin.AppendLine($"- Aylık gelir: {string.Join(", ", ozet.SonAylarGelir.Select(a => string.Create(Turkce, $"{a.Ay} {a.Tutar:N0} TL")))}");
        metin.AppendLine($"- Enstrümana göre öğrenci: {string.Join(", ", ozet.Dagilim.Select(d => $"{d.Enstruman} {d.OgrenciSayisi}"))}");
        return metin.ToString();
    }
}
