namespace MuzikKursu.Core.Varliklar;

/// <summary>Veritabanında tutulan her nesnenin atası.</summary>
public abstract class VarlikTemel
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    /// <summary>Hata yoksa boş liste döner. Alt sınıflar kendi kurallarını ekler.</summary>
    public virtual IReadOnlyList<string> Dogrula() => [];
}
