using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class DersServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Ders>(fabrika)
{
    public const int EnFazlaHafta = 52;

    protected override string VarlikAdi => "Ders";
    protected override string[] ListeIliskileri => ["Kurs.Egitmen", "Derslik"];
    protected override IEnumerable<Ders> Sirala(IEnumerable<Ders> liste) => liste.OrderBy(d => d.Baslangic);

    public IReadOnlyList<Ders> Aralik(DateTime ilk, DateTime son)
    {
        using var birim = Fabrika.Olustur();
        return [.. Sirala(birim.Depo<Ders>().Listele(d => d.Baslangic < son && d.Bitis > ilk, ListeIliskileri))];
    }

    protected override void KaydetmedenOnce(IIsBirimi birim, Ders varlik) => KurallariUygula(birim, varlik, []);

    /// <summary>
    /// Aynı gün ve saatte haftalık dersler oluşturur. Haftalardan biri bile çakışırsa hiçbiri kaydedilmez.
    /// </summary>
    public IReadOnlyList<Ders> HaftalikPlanla(Ders ilkDers, int hafta)
    {
        if (hafta is < 1 or > EnFazlaHafta)
            throw new DogrulamaIstisnasi($"Hafta sayısı 1 ile {EnFazlaHafta} arasında olmalı.");
        var hatalar = ilkDers.Dogrula();
        if (hatalar.Count > 0) throw new DogrulamaIstisnasi(hatalar);

        using var birim = Fabrika.Olustur();
        var dersler = new List<Ders>();
        for (var i = 0; i < hafta; i++)
        {
            var ders = new Ders
            {
                KursId = ilkDers.KursId, DerslikId = ilkDers.DerslikId, Konu = ilkDers.Konu,
                Baslangic = ilkDers.Baslangic.AddDays(7 * i), Bitis = ilkDers.Bitis.AddDays(7 * i)
            };
            KurallariUygula(birim, ders, dersler);
            birim.Depo<Ders>().Ekle(ders);
            dersler.Add(ders);
        }
        birim.Tamamla();
        return dersler;
    }

    /// <summary>Dersin öğrencilerini, daha önce alınmışsa işaretli yoklamalarıyla getirir.</summary>
    public IReadOnlyList<Yoklama> YoklamaListesi(int dersId)
    {
        using var birim = Fabrika.Olustur();
        var ders = Zorunlu(birim.Depo<Ders>().Bul(dersId, "Kurs.Kayitlar.Ogrenci", "Yoklamalar.Ogrenci"), VarlikAdi, dersId);
        var alinmis = ders.Yoklamalar.ToDictionary(y => y.OgrenciId);
        var kayitlilar = ders.Kurs!.Kayitlar
            .Where(k => k.Durum == KayitDurumu.Aktif && k.BaslangicTarihi <= ders.Baslangic && !alinmis.ContainsKey(k.OgrenciId))
            .Select(k => new Yoklama { DersId = dersId, OgrenciId = k.OgrenciId, Ogrenci = k.Ogrenci });
        return [.. alinmis.Values.Concat(kayitlilar).OrderBy(y => y.Ogrenci!.AdSoyad)];
    }

    /// <summary>Yoklamayı kaydeder ve dersi "Yapıldı" durumuna alır.</summary>
    public void YoklamaKaydet(int dersId, IEnumerable<Yoklama> yoklamalar)
    {
        using var birim = Fabrika.Olustur();
        var ders = Zorunlu(birim.Depo<Ders>().Bul(dersId), VarlikAdi, dersId);
        if (ders.Durum == DersDurumu.Iptal) throw new IsKuraliIstisnasi("İptal edilmiş dersin yoklaması alınamaz.");

        foreach (var y in yoklamalar)
        {
            // Ekrandaki nesnelerin ilişkilerini taşımamak için yalnızca alanlar kopyalanır.
            var satir = new Yoklama { Id = y.Id, OlusturmaTarihi = y.OlusturmaTarihi, DersId = dersId, OgrenciId = y.OgrenciId, Katildi = y.Katildi, GelisimNotu = y.GelisimNotu };
            if (satir.Id == 0) birim.Depo<Yoklama>().Ekle(satir);
            else birim.Depo<Yoklama>().Guncelle(satir);
        }
        ders.Durum = DersDurumu.Yapildi;
        birim.Depo<Ders>().Guncelle(ders);
        birim.Tamamla();
    }

    protected override void SilmedenOnce(IIsBirimi birim, Ders varlik)
    {
        if (varlik.Durum == DersDurumu.Yapildi)
            throw new IsKuraliIstisnasi("Yapılmış ders silinemez; yoklama ve eğitmen hakedişi bu derse bağlı.");
    }

    private void KurallariUygula(IIsBirimi birim, Ders ders, IReadOnlyCollection<Ders> yeniDersler)
    {
        if (ders.Durum == DersDurumu.Iptal) return;

        var kurs = Zorunlu(birim.Depo<Kurs>().Bul(ders.KursId, "Kayitlar", "Egitmen"), "Kurs", ders.KursId);
        var derslik = Zorunlu(birim.Depo<Derslik>().Bul(ders.DerslikId), "Derslik", ders.DerslikId);
        if (kurs.DoluYer > derslik.Kapasite)
            throw new IsKuraliIstisnasi($"{derslik.Ad} {derslik.Kapasite} kişilik, kursta {kurs.DoluYer} öğrenci var.");

        DateTime basla = ders.Baslangic, bit = ders.Bitis;
        var ogrenciler = kurs.Kayitlar.Where(k => k.Durum == KayitDurumu.Aktif).Select(k => k.OgrenciId).ToHashSet();
        var ayniSaattekiler = birim.Depo<Ders>()
            .Listele(d => d.Id != ders.Id && d.Baslangic < bit && d.Bitis > basla, "Kurs.Kayitlar")
            .Concat(yeniDersler)
            .Where(ders.CakisiyorMu);

        var zaman = $"{basla:dd.MM.yyyy HH:mm}";
        foreach (var diger in ayniSaattekiler)
        {
            var digerKurs = diger.Kurs ?? kurs;
            if (diger.DerslikId == ders.DerslikId)
                throw new IsKuraliIstisnasi($"{zaman}: {derslik.Ad} dolu ({digerKurs.Ad}).");
            if (digerKurs.EgitmenId == kurs.EgitmenId)
                throw new IsKuraliIstisnasi($"{zaman}: {kurs.Egitmen?.AdSoyad ?? "Eğitmen"} başka bir derste ({digerKurs.Ad}).");
            if (digerKurs.Kayitlar.Any(k => k.Durum == KayitDurumu.Aktif && ogrenciler.Contains(k.OgrenciId)))
                throw new IsKuraliIstisnasi($"{zaman}: Kurstaki bir öğrencinin aynı saatte {digerKurs.Ad} dersi var.");
        }
    }
}
