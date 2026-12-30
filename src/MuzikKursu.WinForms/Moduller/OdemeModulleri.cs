using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;
using MuzikKursu.WinForms.Raporlar;

namespace MuzikKursu.WinForms.Moduller;

public sealed record OdemeSatiri(int Id, string MakbuzNo, DateTime Tarih, string Ogrenci, string Kurs, decimal Tutar, string Yontem, string? Aciklama) : ISatir;

public sealed class OdemeModulu(Uygulama uygulama) : ListeModulu<OdemeSatiri>(uygulama)
{
    public override string Baslik => "Ödemeler";
    public override bool Duzenlenebilir => false;
    public override bool Silinebilir => Uygulama.YoneticiMi;
    public override IEnumerable<ModulIslemi> EkIslemler => [new("Makbuz (PDF)", "pdf", MakbuzKaydet)];

    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
    [
        new("MakbuzNo", "Makbuz no", 130), new("Tarih", "Tarih", 90, "dd.MM.yyyy"), new("Ogrenci", "Öğrenci", 150), new("Kurs", "Kurs", 150),
        new("Tutar", "Tutar (TL)", 100, "n2", Toplam: true), new("Yontem", "Yöntem", 90), new("Aciklama", "Açıklama", 150)
    ];

    protected override IReadOnlyList<OdemeSatiri> SatirlariGetir() =>
        [.. Uygulama.Odemeler.Listele().Select(o => new OdemeSatiri(o.Id, o.MakbuzNo, o.Tarih, o.Kayit!.Ogrenci!.AdSoyad, o.Kayit.Kurs!.Ad, o.Tutar, o.Yontem.Metin(), o.Aciklama))];

    protected override DuzenlemeFormu? FormAc(int? id) => id is null ? new OdemeFormu(Uygulama) : null;
    protected override void KaydiSil(int id) => Uygulama.Odemeler.Sil(id);

    private void MakbuzKaydet()
    {
        if (SeciliZorunlu() is not { } satir) return;
        Arayuz.DosyaKaydet(this, satir.MakbuzNo, "pdf", yol =>
        {
            using var makbuz = new OdemeMakbuzu(Uygulama.Odemeler.MakbuzIcinGetir(satir.Id));
            makbuz.ExportToPdf(yol);
        });
    }
}

public sealed record GecikenSatiri(int Id, string Ogrenci, string Telefon, string Kurs, decimal ToplamUcret, decimal Odenen, decimal Geciken) : ISatir;

/// <summary>Taksiti gecikenler. Kayıt eklenmez; yalnızca ödeme alınabilir ve liste dışa aktarılabilir.</summary>
public sealed class GecikenModulu(Uygulama uygulama) : ListeModulu<GecikenSatiri>(uygulama)
{
    public override string Baslik => "Geciken taksitler";
    public override bool Eklenebilir => false;
    public override bool Duzenlenebilir => false;
    public override bool Silinebilir => false;
    public override IEnumerable<ModulIslemi> EkIslemler => [new("Ödeme al", "odeme", OdemeAl)];

    protected override IReadOnlyList<SutunTanimi> Sutunlar =>
    [
        new("Ogrenci", "Öğrenci", 160), new("Telefon", "Aranacak telefon", 130), new("Kurs", "Kurs", 160), new("ToplamUcret", "Toplam (TL)", 110, "n2"),
        new("Odenen", "Ödenen (TL)", 110, "n2"), new("Geciken", "Geciken (TL)", 110, "n2", Toplam: true)
    ];

    protected override IReadOnlyList<GecikenSatiri> SatirlariGetir() =>
        [.. Uygulama.Odemeler.Gecikenler().Select(g => new GecikenSatiri(g.KayitId, g.Ogrenci, TelefonBicimi.Goster(g.Telefon), g.Kurs, g.ToplamUcret, g.Odenen, g.Geciken))];

    protected override Color? RenkSec(GecikenSatiri satir, string alan) => alan == "Geciken" ? Color.FromArgb(192, 57, 43) : null;

    private void OdemeAl()
    {
        if (SeciliZorunlu() is not { } satir) return;
        Arayuz.Dene(this, () =>
        {
            using var form = new OdemeFormu(Uygulama, satir.Id);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        });
    }
}
