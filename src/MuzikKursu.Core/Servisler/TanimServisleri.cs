using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class EnstrumanServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Enstruman>(fabrika)
{
    protected override string VarlikAdi => "Enstrüman";
    protected override IEnumerable<Enstruman> Sirala(IEnumerable<Enstruman> liste) => liste.OrderBy(e => e.Ad);

    protected override void KaydetmedenOnce(IIsBirimi birim, Enstruman varlik)
    {
        if (birim.Depo<Enstruman>().VarMi(e => e.Ad == varlik.Ad && e.Id != varlik.Id))
            throw new IsKuraliIstisnasi($"\"{varlik.Ad}\" zaten tanımlı.");
    }

    protected override void SilmedenOnce(IIsBirimi birim, Enstruman varlik)
    {
        if (birim.Depo<Egitmen>().VarMi(e => e.EnstrumanId == varlik.Id) || birim.Depo<Kurs>().VarMi(k => k.EnstrumanId == varlik.Id))
            throw new IsKuraliIstisnasi("Bu enstrümana bağlı eğitmen veya kurs var, silinemez.");
    }
}

public class DerslikServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Derslik>(fabrika)
{
    protected override string VarlikAdi => "Derslik";
    protected override IEnumerable<Derslik> Sirala(IEnumerable<Derslik> liste) => liste.OrderBy(d => d.Ad);

    protected override void KaydetmedenOnce(IIsBirimi birim, Derslik varlik)
    {
        if (birim.Depo<Derslik>().VarMi(d => d.Ad == varlik.Ad && d.Id != varlik.Id))
            throw new IsKuraliIstisnasi($"\"{varlik.Ad}\" adında bir derslik zaten var.");
    }

    protected override void SilmedenOnce(IIsBirimi birim, Derslik varlik)
    {
        if (birim.Depo<Ders>().VarMi(d => d.DerslikId == varlik.Id))
            throw new IsKuraliIstisnasi("Bu derslikte planlanmış veya yapılmış dersler var, silinemez.");
    }
}
