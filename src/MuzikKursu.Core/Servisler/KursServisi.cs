using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class KursServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Kurs>(fabrika)
{
    protected override string VarlikAdi => "Kurs";
    protected override string[] ListeIliskileri => ["Enstruman", "Egitmen", "Kayitlar"];
    protected override IEnumerable<Kurs> Sirala(IEnumerable<Kurs> liste) => liste.OrderByDescending(k => k.Aktif).ThenBy(k => k.Ad);

    protected override void KaydetmedenOnce(IIsBirimi birim, Kurs varlik)
    {
        var egitmen = Zorunlu(birim.Depo<Egitmen>().Bul(varlik.EgitmenId), "Eğitmen", varlik.EgitmenId);
        if (egitmen.EnstrumanId != varlik.EnstrumanId)
            throw new IsKuraliIstisnasi($"{egitmen.AdSoyad} bu enstrümanın eğitmeni değil.");

        if (varlik.Id == 0) return;
        var dolu = birim.Depo<Kayit>().Listele(k => k.KursId == varlik.Id).Count(k => k.YerTutuyorMu);
        if (dolu > varlik.Kontenjan)
            throw new IsKuraliIstisnasi($"Kursta {dolu} kayıtlı öğrenci var, kontenjan bunun altına düşürülemez.");
    }

    protected override void SilmedenOnce(IIsBirimi birim, Kurs varlik)
    {
        if (birim.Depo<Kayit>().VarMi(k => k.KursId == varlik.Id) || birim.Depo<Ders>().VarMi(d => d.KursId == varlik.Id))
            throw new IsKuraliIstisnasi("Kaydı veya dersi bulunan kurs silinemez. Bunun yerine kursu pasif yapabilirsiniz.");
    }
}
