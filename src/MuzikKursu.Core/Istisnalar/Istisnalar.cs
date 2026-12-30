namespace MuzikKursu.Core.Istisnalar;

/// <summary>Uygulamanın bilerek fırlattığı bütün hataların ortak atası. Mesajı kullanıcıya gösterilebilir.</summary>
public abstract class MuzikKursuIstisnasi : Exception
{
    protected MuzikKursuIstisnasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
}

/// <summary>Formdan gelen bilgiler eksik veya hatalı.</summary>
public sealed class DogrulamaIstisnasi : MuzikKursuIstisnasi
{
    public IReadOnlyList<string> Hatalar { get; }

    public DogrulamaIstisnasi(IReadOnlyList<string> hatalar)
        : base(string.Join(Environment.NewLine, hatalar)) => Hatalar = hatalar;

    public DogrulamaIstisnasi(string hata) : this([hata]) { }
}

/// <summary>Bilgiler geçerli ama bir kurs kuralına takılıyor (kontenjan, çakışma vb.).</summary>
public sealed class IsKuraliIstisnasi(string mesaj) : MuzikKursuIstisnasi(mesaj);

public sealed class KayitBulunamadiIstisnasi(string varlik, int id)
    : MuzikKursuIstisnasi($"{varlik} bulunamadı (No: {id}). Kayıt silinmiş olabilir.");

public sealed class VeriErisimIstisnasi(string mesaj, Exception? icHata = null) : MuzikKursuIstisnasi(mesaj, icHata);

public sealed class YapayZekaIstisnasi(string mesaj, Exception? icHata = null) : MuzikKursuIstisnasi(mesaj, icHata);
