using System.Globalization;
using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class OgrenciServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Ogrenci>(fabrika)
{
    protected override string VarlikAdi => "Öğrenci";
    protected override string[] ListeIliskileri => ["Kayitlar.Kurs", "Kayitlar.Odemeler"];

    protected override IEnumerable<Ogrenci> Sirala(IEnumerable<Ogrenci> liste) => liste.AdaGoreSirala();

    protected override void KaydetmedenOnce(IIsBirimi birim, Ogrenci varlik)
    {
        // Telefon tek başına benzersiz değil: kardeşler aynı numarayı kullanabilir.
        if (birim.Depo<Ogrenci>().VarMi(o => o.Id != varlik.Id && o.Telefon == varlik.Telefon && o.Ad == varlik.Ad && o.Soyad == varlik.Soyad))
            throw new IsKuraliIstisnasi($"{varlik.AdSoyad} aynı telefon numarasıyla zaten kayıtlı.");
    }

    protected override void SilmedenOnce(IIsBirimi birim, Ogrenci varlik)
    {
        if (birim.Depo<Kayit>().VarMi(k => k.OgrenciId == varlik.Id))
            throw new IsKuraliIstisnasi("Kurs kaydı bulunan öğrenci silinemez. Bunun yerine öğrenciyi pasif yapabilirsiniz.");
    }
}

public class EgitmenServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Egitmen>(fabrika)
{
    protected override string VarlikAdi => "Eğitmen";
    protected override string[] ListeIliskileri => ["Enstruman", "Kurslar"];

    protected override IEnumerable<Egitmen> Sirala(IEnumerable<Egitmen> liste) => liste.AdaGoreSirala();

    protected override void SilmedenOnce(IIsBirimi birim, Egitmen varlik)
    {
        if (birim.Depo<Kurs>().VarMi(k => k.EgitmenId == varlik.Id))
            throw new IsKuraliIstisnasi("Kursu bulunan eğitmen silinemez. Bunun yerine eğitmeni pasif yapabilirsiniz.");
    }

    /// <summary>Eğitmenin verilen aydaki yapılmış derslerinden doğan ücreti.</summary>
    public decimal AylikHakedis(int egitmenId, int yil, int ay)
    {
        var ilk = new DateTime(yil, ay, 1);
        var son = ilk.AddMonths(1);
        using var birim = Fabrika.Olustur();
        var egitmen = Zorunlu(birim.Depo<Egitmen>().Bul(egitmenId), VarlikAdi, egitmenId);
        var dersler = birim.Depo<Ders>().Listele(d => d.Kurs!.EgitmenId == egitmenId && d.Baslangic >= ilk && d.Baslangic < son);
        return egitmen.HakedisHesapla(dersler);
    }
}

internal static class KisiSiralama
{
    private static readonly StringComparer Turkce = StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true);

    /// <summary>Ç, Ş, İ gibi harfleri alfabedeki doğru yerine koyarak sıralar. Kalıtım sayesinde her Kisi türünde çalışır.</summary>
    public static IEnumerable<T> AdaGoreSirala<T>(this IEnumerable<T> kisiler) where T : Kisi =>
        kisiler.OrderBy(k => k.Ad, Turkce).ThenBy(k => k.Soyad, Turkce);
}
