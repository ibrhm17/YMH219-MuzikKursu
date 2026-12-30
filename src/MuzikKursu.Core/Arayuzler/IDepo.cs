using System.Linq.Expressions;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Arayuzler;

/// <summary>Bir varlık türü için veri erişim sözleşmesi. İş mantığı, arkada hangi veritabanı olduğunu bilmez.</summary>
public interface IDepo<T> where T : VarlikTemel
{
    /// <param name="filtre">Boşsa bütün kayıtlar gelir.</param>
    /// <param name="iliskiler">Birlikte yüklenecek ilişkiler, örneğin "Kurs.Enstruman".</param>
    IReadOnlyList<T> Listele(Expression<Func<T, bool>>? filtre = null, params string[] iliskiler);
    T? Bul(int id, params string[] iliskiler);
    bool VarMi(Expression<Func<T, bool>> filtre);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
}

/// <summary>Birlikte kaydedilmesi gereken değişiklikleri tek işlemde toplar.</summary>
public interface IIsBirimi : IDisposable
{
    IDepo<T> Depo<T>() where T : VarlikTemel;
    void Tamamla();
}

public interface IIsBirimiFabrikasi
{
    IIsBirimi Olustur();
}
