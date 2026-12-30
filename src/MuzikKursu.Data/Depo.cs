using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Data;

/// <summary>IDepo sözleşmesinin Entity Framework Core karşılığı.</summary>
internal sealed class Depo<T>(MuzikKursuContext baglam) : IDepo<T> where T : VarlikTemel
{
    public IReadOnlyList<T> Listele(Expression<Func<T, bool>>? filtre = null, params string[] iliskiler)
    {
        var sorgu = Sorgu(iliskiler);
        return filtre is null ? sorgu.ToList() : sorgu.Where(filtre).ToList();
    }

    public T? Bul(int id, params string[] iliskiler) => Sorgu(iliskiler).FirstOrDefault(v => v.Id == id);

    public bool VarMi(Expression<Func<T, bool>> filtre) => baglam.Set<T>().Any(filtre);

    // Entry üzerinden çalışmak yalnızca bu nesneyi işaretler, bağlı nesnelere dokunmaz.
    public void Ekle(T varlik) => baglam.Entry(varlik).State = EntityState.Added;
    public void Guncelle(T varlik) => baglam.Entry(varlik).State = EntityState.Modified;
    public void Sil(T varlik) => baglam.Entry(varlik).State = EntityState.Deleted;

    private IQueryable<T> Sorgu(string[] iliskiler) =>
        iliskiler.Aggregate(baglam.Set<T>().AsNoTrackingWithIdentityResolution(), (sorgu, iliski) => sorgu.Include(iliski));
}

internal sealed class IsBirimi(MuzikKursuContext baglam) : IIsBirimi
{
    private readonly Dictionary<Type, object> _depolar = [];

    public IDepo<T> Depo<T>() where T : VarlikTemel
    {
        if (!_depolar.TryGetValue(typeof(T), out var depo))
            _depolar[typeof(T)] = depo = new Depo<T>(baglam);
        return (IDepo<T>)depo;
    }

    public void Tamamla()
    {
        try
        {
            baglam.SaveChanges();
        }
        catch (DbUpdateException hata)
        {
            throw new VeriErisimIstisnasi("Değişiklikler veritabanına kaydedilemedi. Kayıt başka bir kayda bağlı olabilir veya aynısı zaten vardır.", hata);
        }
    }

    public void Dispose() => baglam.Dispose();
}
