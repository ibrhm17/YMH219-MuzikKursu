using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Indirimler;
using MuzikKursu.Core.Servisler;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Data;

/// <summary>
/// Sunum ve deneme için hayali veriler ekler. Kayıtlar doğrudan tabloya yazılmaz, servislerden geçer;
/// böylece örnek veri de kontenjan, çakışma ve ödeme kurallarına uyar.
/// </summary>
public static class OrnekVeri
{
    private const int GecmisHafta = 8;
    private const int ToplamHafta = 14;

    public static bool YuklenebilirMi(IIsBirimiFabrikasi fabrika)
    {
        using var birim = fabrika.Olustur();
        return !birim.Depo<Ogrenci>().VarMi(o => o.Id > 0) && !birim.Depo<Enstruman>().VarMi(e => e.Id > 0);
    }

    public static void Yukle(IIsBirimiFabrikasi fabrika, DateTime bugun)
    {
        if (!YuklenebilirMi(fabrika)) return;

        var rastgele = new Random(219); // sabit tohum: her yüklemede aynı veri oluşur
        var enstrumanlar = EnstrumanlariEkle(new EnstrumanServisi(fabrika));
        var derslikler = DerslikleriEkle(new DerslikServisi(fabrika));
        var egitmenler = EgitmenleriEkle(new EgitmenServisi(fabrika), enstrumanlar);
        var kurslar = KurslariEkle(new KursServisi(fabrika), enstrumanlar, egitmenler);
        var ogrenciler = OgrencileriEkle(new OgrenciServisi(fabrika), bugun);
        KayitVeOdemeleriEkle(fabrika, ogrenciler, kurslar, bugun, rastgele);
        DersleriEkle(new DersServisi(fabrika), kurslar, derslikler, bugun, rastgele);
    }

    private static Dictionary<string, Enstruman> EnstrumanlariEkle(EnstrumanServisi servis)
    {
        (string Ad, EnstrumanKategorisi Kategori)[] liste =
        [
            ("Gitar", EnstrumanKategorisi.Telli), ("Bağlama", EnstrumanKategorisi.Telli), ("Keman", EnstrumanKategorisi.Telli),
            ("Piyano", EnstrumanKategorisi.Tuslu), ("Yan flüt", EnstrumanKategorisi.Uflemeli),
            ("Davul", EnstrumanKategorisi.Vurmali), ("Şan", EnstrumanKategorisi.Vokal)
        ];
        return liste.Select(e => Kaydet(servis, new Enstruman { Ad = e.Ad, Kategori = e.Kategori })).ToDictionary(e => e.Ad);
    }

    private static List<Derslik> DerslikleriEkle(DerslikServisi servis) =>
    [
        Kaydet(servis, new Derslik { Ad = "Büyük salon", Kapasite = 15 }),
        Kaydet(servis, new Derslik { Ad = "Atölye", Kapasite = 8 }),
        Kaydet(servis, new Derslik { Ad = "Stüdyo 1", Kapasite = 3 }),
        Kaydet(servis, new Derslik { Ad = "Stüdyo 2", Kapasite = 3 })
    ];

    private static Dictionary<string, Egitmen> EgitmenleriEkle(EgitmenServisi servis, Dictionary<string, Enstruman> enstrumanlar)
    {
        (string Ad, string Soyad, string Brans, decimal Ucret)[] liste =
        [
            ("Deniz", "Aksoy", "Gitar", 450), ("Hasan", "Karaca", "Bağlama", 420), ("Elif", "Sönmez", "Keman", 500),
            ("Selin", "Uçar", "Piyano", 550), ("Mert", "Yalçın", "Davul", 430), ("Çiğdem", "Oral", "Şan", 480)
        ];
        var sira = 0;
        return liste.Select(e => Kaydet(servis, new Egitmen
        {
            Ad = e.Ad, Soyad = e.Soyad, EnstrumanId = enstrumanlar[e.Brans].Id, SaatlikUcret = e.Ucret,
            Telefon = $"50000001{++sira:D2}", IseBaslama = new DateTime(2024, 9, 1)
        })).ToDictionary(e => liste.First(l => l.Ad == e.Ad).Brans);
    }

    private static List<Kurs> KurslariEkle(KursServisi servis, Dictionary<string, Enstruman> ens, Dictionary<string, Egitmen> egt)
    {
        Kurs Doldur(Kurs k, string ad, string brans, Seviye seviye, int ay, decimal ucret)
        {
            (k.Ad, k.EnstrumanId, k.EgitmenId, k.Seviye, k.SureAy, k.AylikUcret) = (ad, ens[brans].Id, egt[brans].Id, seviye, ay, ucret);
            return Kaydet(servis, k);
        }
        return
        [
            Doldur(new GrupKursu { AzamiKisi = 8 }, "Gitara giriş", "Gitar", Seviye.Baslangic, 6, 2000),
            Doldur(new GrupKursu { AzamiKisi = 6 }, "Bağlama atölyesi", "Bağlama", Seviye.Baslangic, 6, 1800),
            Doldur(new GrupKursu { AzamiKisi = 12 }, "Koro ve şan", "Şan", Seviye.Orta, 8, 1500),
            Doldur(new GrupKursu { AzamiKisi = 4 }, "Ritim ve davul", "Davul", Seviye.Baslangic, 4, 2200),
            Doldur(new BireyselKurs(), "Piyano birebir A", "Piyano", Seviye.Baslangic, 6, 4000),
            Doldur(new BireyselKurs(), "Piyano birebir B", "Piyano", Seviye.Ileri, 6, 4800),
            Doldur(new BireyselKurs(), "Keman birebir", "Keman", Seviye.Orta, 6, 4200),
            Doldur(new BireyselKurs(), "Gitar birebir", "Gitar", Seviye.Ileri, 3, 3600)
        ];
    }

    private static List<Ogrenci> OgrencileriEkle(OgrenciServisi servis, DateTime bugun)
    {
        (string Ad, string Soyad, int Yas)[] liste =
        [
            ("Ada", "Yılmaz", 11), ("Ali", "Çetin", 16), ("Aslı", "Demir", 22), ("Baran", "Koç", 14), ("Beren", "Şahin", 9),
            ("Can", "Öztürk", 27), ("Defne", "Arslan", 12), ("Ece", "Kurt", 19), ("Emir", "Doğan", 10), ("İpek", "Güneş", 31),
            ("Kaan", "Polat", 17), ("Lale", "Erdem", 45), ("Mina", "Yıldız", 8), ("Onur", "Tekin", 24), ("Poyraz", "Ateş", 13),
            ("Şule", "Bulut", 38), ("Umut", "Kaplan", 20), ("Zeynep", "Acar", 15)
        ];
        var sira = 0;
        return [.. liste.Select(o =>
        {
            sira++;
            return Kaydet(servis, new Ogrenci
            {
                Ad = o.Ad, Soyad = o.Soyad, DogumTarihi = bugun.AddYears(-o.Yas).AddDays(-17 * sira % 300),
                Telefon = $"50000002{sira:D2}", Seviye = (Seviye)(1 + sira % 3),
                VeliAdi = o.Yas < 18 ? $"Veli {o.Soyad}" : null, VeliTelefon = o.Yas < 18 ? $"50000003{sira:D2}" : ""
            });
        })];
    }

    private static void KayitVeOdemeleriEkle(IIsBirimiFabrikasi fabrika, List<Ogrenci> ogr, List<Kurs> kurs, DateTime bugun, Random rastgele)
    {
        var kayitServisi = new KayitServisi(fabrika, IndirimHesaplayici.Varsayilan());
        var odemeServisi = new OdemeServisi(fabrika);
        (int Kurs, int[] Ogrenciler)[] plan =
        [
            (0, [0, 1, 3, 7, 10, 13]), (1, [5, 11, 15, 16]), (2, [2, 4, 6, 8, 9, 12, 17]), (3, [10, 14, 3]),
            (4, [4]), (5, [2]), (6, [6]), (7, [5])
        ];

        foreach (var (kursSira, ogrenciler) in plan)
        foreach (var ogrenciSira in ogrenciler)
        {
            var baslangic = bugun.Date.AddDays(-7 * GecmisHafta - rastgele.Next(1, 50));
            var kayit = kayitServisi.KayitYap(ogr[ogrenciSira].Id, kurs[kursSira].Id, baslangic);

            for (var ay = 0; ay < kayit.SureAy && baslangic.AddMonths(ay) <= bugun; ay++)
            {
                if (ay > 0 && rastgele.Next(6) == 0) break; // bazı öğrencilerin taksiti geciksin
                odemeServisi.Kaydet(new Odeme
                {
                    KayitId = kayit.Id, Tutar = kayit.AylikTaksit, Tarih = baslangic.AddMonths(ay),
                    Yontem = (OdemeYontemi)rastgele.Next(1, 4), Aciklama = $"{ay + 1}. taksit"
                });
            }
        }
    }

    private static void DersleriEkle(DersServisi servis, List<Kurs> kurs, List<Derslik> derslik, DateTime bugun, Random rastgele)
    {
        var pazartesi = bugun.Date.AddDays(-(((int)bugun.DayOfWeek + 6) % 7)).AddDays(-7 * GecmisHafta);
        (int Kurs, int Derslik, int Gun, int Saat, int Dakika)[] program =
        [
            (0, 1, 0, 17, 90), (0, 1, 3, 17, 90), (1, 1, 1, 18, 90), (2, 0, 2, 18, 120), (2, 0, 5, 11, 120),
            (3, 1, 4, 16, 60), (4, 2, 2, 15, 60), (5, 2, 1, 16, 60), (6, 3, 4, 14, 60), (7, 3, 5, 14, 60)
        ];
        string[] notlar = ["Ritim takibi gelişti", "Ev çalışması eksik", "Yeni parçaya geçildi", "Tempo ile çalışmalı", "Çok istekli"];

        foreach (var p in program)
        {
            var basla = pazartesi.AddDays(p.Gun).AddHours(p.Saat);
            var dersler = servis.HaftalikPlanla(new Ders
            {
                KursId = kurs[p.Kurs].Id, DerslikId = derslik[p.Derslik].Id,
                Baslangic = basla, Bitis = basla.AddMinutes(p.Dakika)
            }, ToplamHafta);

            foreach (var ders in dersler.Where(d => d.Bitis < bugun))
            {
                var yoklama = servis.YoklamaListesi(ders.Id);
                foreach (var y in yoklama)
                {
                    y.Katildi = rastgele.Next(100) < 88;
                    if (y.Katildi && rastgele.Next(3) == 0) y.GelisimNotu = notlar[rastgele.Next(notlar.Length)];
                }
                servis.YoklamaKaydet(ders.Id, yoklama);
            }
        }
    }

    private static T Kaydet<T>(ServisTemel<T> servis, T varlik) where T : VarlikTemel
    {
        servis.Kaydet(varlik);
        return varlik;
    }
}
