using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;
using MuzikKursu.WinForms.Raporlar;

namespace MuzikKursu.WinForms.Moduller;

public sealed record OgrenciSatiri(int Id, string AdSoyad, int Yas, string Telefon, string Seviye, string Kurslar, decimal KalanBorc, string Durum) : ISatir;

public sealed class OgrenciModulu(Uygulama uygulama) : ListeModulu<OgrenciSatiri>(uygulama)
{
    public override string Baslik => "Öğrenciler";

    public override IEnumerable<ModulIslemi> EkIslemler =>
        [new("Öğrenci sayısı", "ogrenci", SayiyiGoster)];

    private void SayiyiGoster() =>
        Arayuz.Bilgi(this, $"Aktif öğrenci: {Uygulama.Ogrenciler.Listele().Count(o => o.Aktif)}");

    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
    [
        new("AdSoyad", "Ad soyad", 160), new("Yas", "Yaş", 50), new("Telefon", "Telefon", 110), new("Seviye", "Seviye", 90),
        new("Kurslar", "Aktif kursları", 240), new("KalanBorc", "Kalan borç (TL)", 110, "n2", Toplam: true), new("Durum", "Durum", 70)
    ];

    protected override IReadOnlyList<OgrenciSatiri> SatirlariGetir() =>
        [.. Uygulama.Ogrenciler.Listele().Select(o => new OgrenciSatiri(o.Id, o.AdSoyad, o.Yas, TelefonBicimi.Goster(o.Telefon), o.Seviye.Metin(),
            string.Join(", ", o.Kayitlar.Where(k => k.Durum == KayitDurumu.Aktif).Select(k => k.Kurs!.Ad)),
            o.Kayitlar.Sum(k => k.KalanBorc), o.Aktif ? "Aktif" : "Pasif"))];

    protected override DuzenlemeFormu FormAc(int? id) => new OgrenciFormu(Uygulama, id);
    protected override void KaydiSil(int id) => Uygulama.Ogrenciler.Sil(id);
    protected override Color? RenkSec(OgrenciSatiri satir, string alan) => satir.Durum == "Pasif" ? Color.Gray : null;
}

public sealed record EgitmenSatiri(int Id, string AdSoyad, string Brans, string Telefon, decimal SaatlikUcret, int KursSayisi, decimal BuAyHakedis, string Durum) : ISatir;

public sealed class EgitmenModulu(Uygulama uygulama) : ListeModulu<EgitmenSatiri>(uygulama)
{
    public override string Baslik => "Eğitmenler";

    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
    [
        new("AdSoyad", "Ad soyad", 170), new("Brans", "Branş", 110), new("Telefon", "Telefon", 120), new("SaatlikUcret", "Saatlik ücret (TL)", 120, "n2"),
        new("KursSayisi", "Kurs sayısı", 80), new("BuAyHakedis", "Bu ay hakediş (TL)", 130, "n2", Toplam: true), new("Durum", "Durum", 70)
    ];

    protected override IReadOnlyList<EgitmenSatiri> SatirlariGetir() =>
        [.. Uygulama.Egitmenler.Listele().Select(e => new EgitmenSatiri(e.Id, e.AdSoyad, e.Enstruman!.Ad, TelefonBicimi.Goster(e.Telefon), e.SaatlikUcret,
            e.Kurslar.Count(k => k.Aktif), Uygulama.Egitmenler.AylikHakedis(e.Id, DateTime.Today.Year, DateTime.Today.Month), e.Aktif ? "Aktif" : "Pasif"))];

    protected override DuzenlemeFormu FormAc(int? id) => new EgitmenFormu(Uygulama, id);
    protected override void KaydiSil(int id) => Uygulama.Egitmenler.Sil(id);
    protected override Color? RenkSec(EgitmenSatiri satir, string alan) => satir.Durum == "Pasif" ? Color.Gray : null;
}

public sealed record KullaniciSatiri(int Id, string AdSoyad, string KullaniciAdi, string Yetki) : ISatir;

public sealed class KullaniciModulu(Uygulama uygulama) : ListeModulu<KullaniciSatiri>(uygulama)
{
    public override string Baslik => "Kullanıcılar";
    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
        [new("AdSoyad", "Ad soyad", 200), new("KullaniciAdi", "Kullanıcı adı", 150), new("Yetki", "Yetki", 120)];
    protected override IReadOnlyList<KullaniciSatiri> SatirlariGetir() =>
        [.. Uygulama.Kullanicilar.Listele().Select(k => new KullaniciSatiri(k.Id, k.AdSoyad, k.KullaniciAdi, k.Rol.Metin()))];
    protected override DuzenlemeFormu FormAc(int? id) => new KullaniciFormu(Uygulama, id);
    protected override void KaydiSil(int id) => Uygulama.Kullanicilar.Sil(id);
}

internal static class TelefonBicimi
{
    public static string Goster(string t) => t.Length == 10 ? $"0{t[..3]} {t[3..6]} {t[6..8]} {t[8..]}" : t;
}
