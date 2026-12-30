using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Indirimler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class KayitServisi(IIsBirimiFabrikasi fabrika, IndirimHesaplayici indirimler, TimeProvider? saat = null)
    : ServisTemel<Kayit>(fabrika)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;

    protected override string VarlikAdi => "Kurs kaydı";
    protected override string[] ListeIliskileri => ["Ogrenci", "Kurs", "Odemeler"];
    protected override IEnumerable<Kayit> Sirala(IEnumerable<Kayit> liste) => liste.OrderByDescending(k => k.BaslangicTarihi).ThenByDescending(k => k.Id);

    /// <summary>Kaydetmeden önce ekranda göstermek için ücreti hesaplar.</summary>
    public Kayit OnIzle(int ogrenciId, int kursId, DateTime baslangic)
    {
        using var birim = Fabrika.Olustur();
        return Hazirla(birim, ogrenciId, kursId, baslangic);
    }

    public Kayit KayitYap(int ogrenciId, int kursId, DateTime baslangic)
    {
        using var birim = Fabrika.Olustur();
        var kayit = Hazirla(birim, ogrenciId, kursId, baslangic);
        birim.Depo<Kayit>().Ekle(kayit);
        birim.Tamamla();
        return kayit;
    }

    /// <summary>Kaydı getirir, verilen işlemi uygular ve kaydeder. Örnek: DurumDegistir(5, k => k.Dondur())</summary>
    public void DurumDegistir(int kayitId, Action<Kayit> islem)
    {
        using var birim = Fabrika.Olustur();
        var kayit = Zorunlu(birim.Depo<Kayit>().Bul(kayitId), VarlikAdi, kayitId);
        islem(kayit);
        birim.Depo<Kayit>().Guncelle(kayit);
        birim.Tamamla();
    }

    protected override void SilmedenOnce(IIsBirimi birim, Kayit varlik)
    {
        if (birim.Depo<Odeme>().VarMi(o => o.KayitId == varlik.Id))
            throw new IsKuraliIstisnasi("Ödemesi alınmış kayıt silinemez. Bunun yerine kaydı iptal edebilirsiniz.");
    }

    private Kayit Hazirla(IIsBirimi birim, int ogrenciId, int kursId, DateTime baslangic)
    {
        var ogrenci = Zorunlu(birim.Depo<Ogrenci>().Bul(ogrenciId, "Kayitlar"), "Öğrenci", ogrenciId);
        var kurs = Zorunlu(birim.Depo<Kurs>().Bul(kursId, "Kayitlar"), "Kurs", kursId);

        if (!ogrenci.Aktif) throw new IsKuraliIstisnasi("Pasif öğrenci kursa kaydedilemez.");
        if (!kurs.Aktif) throw new IsKuraliIstisnasi("Bu kurs yeni kayda kapalı.");
        if (kurs.Kayitlar.Any(k => k.OgrenciId == ogrenciId && k.YerTutuyorMu))
            throw new IsKuraliIstisnasi($"{ogrenci.AdSoyad} bu kursa zaten kayıtlı.");
        if (kurs.BosYer == 0)
            throw new IsKuraliIstisnasi($"\"{kurs.Ad}\" kursunun kontenjanı dolu ({kurs.DoluYer}/{kurs.Kontenjan}).");

        var (oran, aciklama) = indirimler.EnIyisi(ogrenci, kurs, _saat.GetLocalNow().DateTime);
        return Kayit.Olustur(ogrenci, kurs, baslangic, oran, aciklama);
    }
}
