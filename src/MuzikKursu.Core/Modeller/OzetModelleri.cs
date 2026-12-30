namespace MuzikKursu.Core.Modeller;

public record GecikenOdeme(int KayitId, string Ogrenci, string Telefon, string Kurs, decimal ToplamUcret, decimal Odenen, decimal Geciken);

public record AylikGelir(string Ay, decimal Tutar);

public record EnstrumanDagilimi(string Enstruman, int OgrenciSayisi);

public record PanelOzeti(
    int AktifOgrenci,
    int AktifKurs,
    int BugunkuDers,
    decimal BuAyGelir,
    decimal GecikenToplam,
    decimal DevamOrani,
    IReadOnlyList<AylikGelir> SonAylarGelir,
    IReadOnlyList<EnstrumanDagilimi> Dagilim);
