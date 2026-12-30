using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;
using MuzikKursu.WinForms.Raporlar;

namespace MuzikKursu.WinForms.Moduller;

public sealed record KursSatiri(int Id, string Ad, string Tur, string Enstruman, string Egitmen, string Seviye, int SureAy, decimal AylikUcret, string Doluluk, string Durum) : ISatir;

public sealed class KursModulu(Uygulama uygulama) : ListeModulu<KursSatiri>(uygulama)
{
    public override string Baslik => "Kurslar";

    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
    [
        new("Ad", "Kurs", 160), new("Tur", "Tür", 75), new("Enstruman", "Enstrüman", 90), new("Egitmen", "Eğitmen", 130), new("Seviye", "Seviye", 85),
        new("SureAy", "Süre (ay)", 70), new("AylikUcret", "Aylık ücret (TL)", 110, "n2"), new("Doluluk", "Doluluk", 70), new("Durum", "Durum", 70)
    ];

    // Tür adı, kontenjan ve ücret alt sınıftan gelir; burada kursun hangi tür olduğu sorulmaz.
    protected override IReadOnlyList<KursSatiri> SatirlariGetir() =>
        [.. Uygulama.Kurslar.Listele().Select(k => new KursSatiri(k.Id, k.Ad, k.TurAdi, k.Enstruman!.Ad, k.Egitmen!.AdSoyad, k.Seviye.Metin(),
            k.SureAy, k.AylikUcret, $"{k.DoluYer}/{k.Kontenjan}", k.Aktif ? "Açık" : "Kapalı"))];

    protected override DuzenlemeFormu FormAc(int? id) => new KursFormu(Uygulama, id);
    protected override void KaydiSil(int id) => Uygulama.Kurslar.Sil(id);
    protected override Color? RenkSec(KursSatiri satir, string alan) => satir.Durum == "Kapalı" ? Color.Gray : null;
}

public sealed record KayitSatiri(int Id, string Ogrenci, string Kurs, DateTime Baslangic, DateTime Bitis, string Indirim, decimal ToplamUcret, decimal Odenen, decimal Kalan, string Durum) : ISatir;

public sealed class KayitModulu(Uygulama uygulama) : ListeModulu<KayitSatiri>(uygulama)
{
    public override string Baslik => "Kurs kayıtları";
    public override bool Duzenlenebilir => false;

    public override IEnumerable<ModulIslemi> EkIslemler =>
    [
        new("Ödeme al", "odeme", OdemeAl),
        new("Dondur", "dondur", () => DurumDegistir("dondurulsun", k => k.Dondur())),
        new("Devam ettir", "devam", () => DurumDegistir("yeniden aktif edilsin", k => k.Devam())),
        new("Tamamla", "tamam", () => DurumDegistir("tamamlandı olarak işaretlensin", k => k.Tamamla())),
        new("İptal et", "sil", () => DurumDegistir("iptal edilsin", k => k.IptalEt()))
    ];

    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
    [
        new("Ogrenci", "Öğrenci", 140), new("Kurs", "Kurs", 140), new("Baslangic", "Başlangıç", 90, "dd.MM.yyyy"), new("Bitis", "Bitiş", 90, "dd.MM.yyyy"),
        new("Indirim", "İndirim", 70), new("ToplamUcret", "Toplam (TL)", 100, "n2", Toplam: true), new("Odenen", "Ödenen (TL)", 100, "n2", Toplam: true),
        new("Kalan", "Kalan (TL)", 100, "n2", Toplam: true), new("Durum", "Durum", 90)
    ];

    protected override IReadOnlyList<KayitSatiri> SatirlariGetir() =>
        [.. Uygulama.Kayitlar.Listele().Select(k => new KayitSatiri(k.Id, k.Ogrenci!.AdSoyad, k.Kurs!.Ad, k.BaslangicTarihi, k.BitisTarihi,
            k.IndirimOrani > 0 ? $"%{k.IndirimOrani * 100:N0}" : "", k.ToplamUcret, k.OdenenTutar, k.KalanBorc, k.Durum.Metin()))];

    protected override DuzenlemeFormu? FormAc(int? id) => id is null ? new KayitFormu(Uygulama) : null;
    protected override void KaydiSil(int id) => Uygulama.Kayitlar.Sil(id);

    protected override Color? RenkSec(KayitSatiri satir, string alan) =>
        satir.Durum == KayitDurumu.Iptal.Metin() ? Color.Gray : null;

    private void OdemeAl()
    {
        if (SeciliZorunlu() is not { } satir) return;
        Arayuz.Dene(this, () =>
        {
            using var form = new OdemeFormu(Uygulama, satir.Id);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        });
    }

    private void DurumDegistir(string soru, Action<Kayit> islem)
    {
        if (SeciliZorunlu() is not { } satir || !Arayuz.Onay(this, $"{satir.Ogrenci}, {satir.Kurs} kaydı {soru} mı?")) return;
        Calistir(() => Uygulama.Kayitlar.DurumDegistir(satir.Id, islem));
    }
}

public sealed record EnstrumanSatiri(int Id, string Ad, string Kategori) : ISatir;

public sealed class EnstrumanModulu(Uygulama uygulama) : ListeModulu<EnstrumanSatiri>(uygulama)
{
    public override string Baslik => "Enstrümanlar";
    protected override IReadOnlyList<SutunTanimi> Sutunlar => [new("Ad", "Enstrüman", 200), new("Kategori", "Kategori", 150)];
    protected override IReadOnlyList<EnstrumanSatiri> SatirlariGetir() =>
        [.. Uygulama.Enstrumanlar.Listele().Select(e => new EnstrumanSatiri(e.Id, e.Ad, e.Kategori.Metin()))];
    protected override DuzenlemeFormu FormAc(int? id) => new EnstrumanFormu(Uygulama, id);
    protected override void KaydiSil(int id) => Uygulama.Enstrumanlar.Sil(id);
}

public sealed record DerslikSatiri(int Id, string Ad, int Kapasite) : ISatir;

public sealed class DerslikModulu(Uygulama uygulama) : ListeModulu<DerslikSatiri>(uygulama)
{
    public override string Baslik => "Derslikler";
    protected override IReadOnlyList<SutunTanimi> Sutunlar => [new("Ad", "Derslik", 200), new("Kapasite", "Kapasite", 100)];
    protected override IReadOnlyList<DerslikSatiri> SatirlariGetir() =>
        [.. Uygulama.Derslikler.Listele().Select(d => new DerslikSatiri(d.Id, d.Ad, d.Kapasite))];
    protected override DuzenlemeFormu FormAc(int? id) => new DerslikFormu(Uygulama, id);
    protected override void KaydiSil(int id) => Uygulama.Derslikler.Sil(id);
}
