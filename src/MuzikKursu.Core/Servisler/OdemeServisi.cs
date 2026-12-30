using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Modeller;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class OdemeServisi(IIsBirimiFabrikasi fabrika, TimeProvider? saat = null) : ServisTemel<Odeme>(fabrika)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;

    protected override string VarlikAdi => "Ödeme";
    protected override string[] ListeIliskileri => ["Kayit.Ogrenci", "Kayit.Kurs"];
    protected override IEnumerable<Odeme> Sirala(IEnumerable<Odeme> liste) => liste.OrderByDescending(o => o.Tarih);

    protected override void KaydetmedenOnce(IIsBirimi birim, Odeme varlik)
    {
        var kayit = Zorunlu(birim.Depo<Kayit>().Bul(varlik.KayitId, "Odemeler"), "Kurs kaydı", varlik.KayitId);
        if (kayit.Durum == KayitDurumu.Iptal) throw new IsKuraliIstisnasi("İptal edilmiş kayda ödeme alınamaz.");
        if (varlik.Tarih.Date > _saat.GetLocalNow().Date) throw new IsKuraliIstisnasi("Ödeme tarihi gelecekte olamaz.");

        var digerOdemeler = kayit.Odemeler.Where(o => o.Id != varlik.Id).Sum(o => o.Tutar);
        var kalan = kayit.ToplamUcret - digerOdemeler;
        if (varlik.Tutar > kalan)
            throw new IsKuraliIstisnasi($"Tutar kalan borçtan ({kalan:N2} TL) fazla olamaz.");
    }

    public Odeme MakbuzIcinGetir(int odemeId)
    {
        using var birim = Fabrika.Olustur();
        return Zorunlu(birim.Depo<Odeme>().Bul(odemeId, "Kayit.Ogrenci", "Kayit.Kurs", "Kayit.Odemeler"), VarlikAdi, odemeId);
    }

    /// <summary>Taksit günü geçtiği halde ödenmemiş borcu olan kayıtlar, borcu en yüksek olandan başlayarak.</summary>
    public IReadOnlyList<GecikenOdeme> Gecikenler()
    {
        var bugun = _saat.GetLocalNow().DateTime;
        using var birim = Fabrika.Olustur();
        return [.. birim.Depo<Kayit>().Listele(k => k.Durum == KayitDurumu.Aktif, "Ogrenci", "Kurs", "Odemeler")
            .Select(k => new GecikenOdeme(k.Id, k.Ogrenci!.AdSoyad,
                k.Ogrenci.ResitMi ? k.Ogrenci.Telefon : k.Ogrenci.VeliTelefon,
                k.Kurs!.Ad, k.ToplamUcret, k.OdenenTutar, k.GecikenBorc(bugun)))
            .Where(g => g.Geciken > 0)
            .OrderByDescending(g => g.Geciken)];
    }
}
