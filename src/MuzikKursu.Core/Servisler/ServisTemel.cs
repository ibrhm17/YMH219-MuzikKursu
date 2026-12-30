using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

/// <summary>
/// Ekle, listele, güncelle ve sil işlemlerinin ortak akışı. Alt servisler yalnızca kendilerine özgü
/// kuralları <see cref="KaydetmedenOnce"/> ve <see cref="SilmedenOnce"/> metotlarını ezerek ekler.
/// </summary>
public abstract class ServisTemel<T>(IIsBirimiFabrikasi fabrika) where T : VarlikTemel
{
    protected IIsBirimiFabrikasi Fabrika { get; } = fabrika;

    protected abstract string VarlikAdi { get; }

    /// <summary>Liste ekranında birlikte yüklenecek ilişkiler.</summary>
    protected virtual string[] ListeIliskileri => [];

    protected virtual IEnumerable<T> Sirala(IEnumerable<T> liste) => liste.OrderBy(v => v.Id);

    public virtual IReadOnlyList<T> Listele()
    {
        using var birim = Fabrika.Olustur();
        return [.. Sirala(birim.Depo<T>().Listele(null, ListeIliskileri))];
    }

    /// <summary>Düzenleme formu için kaydın ilişkisiz, taze bir kopyasını getirir.</summary>
    public T Getir(int id)
    {
        using var birim = Fabrika.Olustur();
        return Zorunlu(birim.Depo<T>().Bul(id), VarlikAdi, id);
    }

    public virtual void Kaydet(T varlik)
    {
        var hatalar = varlik.Dogrula();
        if (hatalar.Count > 0) throw new DogrulamaIstisnasi(hatalar);

        using var birim = Fabrika.Olustur();
        KaydetmedenOnce(birim, varlik);
        if (varlik.Id == 0) birim.Depo<T>().Ekle(varlik);
        else birim.Depo<T>().Guncelle(varlik);
        birim.Tamamla();
    }

    public void Sil(int id)
    {
        using var birim = Fabrika.Olustur();
        var varlik = Zorunlu(birim.Depo<T>().Bul(id), VarlikAdi, id);
        SilmedenOnce(birim, varlik);
        birim.Depo<T>().Sil(varlik);
        birim.Tamamla();
    }

    protected virtual void KaydetmedenOnce(IIsBirimi birim, T varlik) { }
    protected virtual void SilmedenOnce(IIsBirimi birim, T varlik) { }

    protected static TVarlik Zorunlu<TVarlik>(TVarlik? varlik, string ad, int id) where TVarlik : VarlikTemel =>
        varlik ?? throw new KayitBulunamadiIstisnasi(ad, id);
}
