using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Servisler;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.Data;

namespace MuzikKursu.Tests;

public sealed class ServisTestleri : IDisposable
{
    private readonly TestOrtami _o = new();
    private static readonly DateTime Gun = new(2026, 5, 4);

    public void Dispose() => _o.Dispose();

    [Fact]
    public void Ekle_guncelle_sil()
    {
        var servis = new OgrenciServisi(_o.Veritabani);
        var ogrenci = _o.OgrenciEkle(ad: "Ece");

        var taze = servis.Getir(ogrenci.Id);
        taze.Ad = "Ecem";
        servis.Kaydet(taze);
        Assert.Equal("Ecem", Assert.Single(servis.Listele()).Ad);

        servis.Sil(ogrenci.Id);
        Assert.Empty(servis.Listele());
        Assert.Throws<KayitBulunamadiIstisnasi>(() => servis.Getir(ogrenci.Id));
    }

    [Fact]
    public void Kurs_turu_veritabanindan_dogru_sinifla_doner()
    {
        _o.KursEkle(new GrupKursu { AzamiKisi = 5 });
        var kurs = Assert.IsType<GrupKursu>(Assert.Single(_o.Kurslar.Listele()));
        Assert.Equal(5, kurs.Kontenjan);
        Assert.Equal("Gitar", kurs.Enstruman!.Ad);
    }

    [Fact]
    public void Kontenjan_dolunca_kayit_alinmaz_iptal_edilince_yer_acilir()
    {
        var kurs = _o.KursEkle(new BireyselKurs());
        var ilk = _o.Kayitlar.KayitYap(_o.OgrenciEkle().Id, kurs.Id, Gun);
        var ikinci = _o.OgrenciEkle();
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kayitlar.KayitYap(ikinci.Id, kurs.Id, Gun));

        _o.Kayitlar.DurumDegistir(ilk.Id, k => k.IptalEt());
        Assert.True(_o.Kayitlar.KayitYap(ikinci.Id, kurs.Id, Gun).Id > 0);
    }

    [Fact]
    public void En_yuksek_indirim_uygulanir()
    {
        var cocuk = _o.OgrenciEkle(yas: 10);
        var ilk = _o.Kayitlar.KayitYap(cocuk.Id, _o.KursEkle(new BireyselKurs()).Id, Gun);
        var ikinci = _o.Kayitlar.KayitYap(cocuk.Id, _o.KursEkle(new BireyselKurs()).Id, Gun);

        Assert.Equal((0.10m, 2700m), (ilk.IndirimOrani, ilk.ToplamUcret));
        Assert.Equal((0.15m, 2550m), (ikinci.IndirimOrani, ikinci.ToplamUcret));
    }

    [Fact]
    public void Kalan_borctan_fazla_odeme_alinmaz()
    {
        var kayit = _o.Kayitlar.KayitYap(_o.OgrenciEkle().Id, _o.KursEkle(new BireyselKurs()).Id, Gun);
        _o.Odemeler.Kaydet(new Odeme { KayitId = kayit.Id, Tutar = 2500 });

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Odemeler.Kaydet(new Odeme { KayitId = kayit.Id, Tutar = 500.01m }));
        _o.Odemeler.Kaydet(new Odeme { KayitId = kayit.Id, Tutar = 500 });
        Assert.Equal(0, Assert.Single(_o.Kayitlar.Listele()).KalanBorc);
    }

    [Fact]
    public void Ayni_saatte_derslik_veya_egitmen_cakisamaz()
    {
        var deniz = _o.EgitmenEkle();
        var kursA = _o.KursEkle(new GrupKursu(), deniz);
        var kursB = _o.KursEkle(new GrupKursu(), deniz);
        var kursC = _o.KursEkle(new GrupKursu(), _o.EgitmenEkle("Başka"));
        _o.Dersler.Kaydet(YeniDers(kursA, _o.Salon, 10));

        var derslik = Assert.Throws<IsKuraliIstisnasi>(() => _o.Dersler.Kaydet(YeniDers(kursC, _o.Salon, 10)));
        Assert.Contains("Salon dolu", derslik.Message);
        var egitmen = Assert.Throws<IsKuraliIstisnasi>(() => _o.Dersler.Kaydet(YeniDers(kursB, _o.Oda, 10)));
        Assert.Contains("Deniz", egitmen.Message);

        _o.Dersler.Kaydet(YeniDers(kursC, _o.Oda, 10));
        _o.Dersler.Kaydet(YeniDers(kursB, _o.Salon, 11));
        Assert.Equal(3, _o.Dersler.Listele().Count);
    }

    [Fact]
    public void Ogrencinin_iki_dersi_ayni_saatte_olamaz()
    {
        var ogrenci = _o.OgrenciEkle();
        var kursA = _o.KursEkle(new GrupKursu());
        var kursB = _o.KursEkle(new GrupKursu());
        _o.Kayitlar.KayitYap(ogrenci.Id, kursA.Id, Gun);
        _o.Kayitlar.KayitYap(ogrenci.Id, kursB.Id, Gun);
        _o.Dersler.Kaydet(YeniDers(kursA, _o.Salon, 10));

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Dersler.Kaydet(YeniDers(kursB, _o.Oda, 10)));
    }

    [Fact]
    public void Haftalik_planda_tek_cakisma_butun_plani_iptal_eder()
    {
        var kurs = _o.KursEkle(new GrupKursu());
        var engel = YeniDers(_o.KursEkle(new GrupKursu()), _o.Salon, 10);
        (engel.Baslangic, engel.Bitis) = (engel.Baslangic.AddDays(14), engel.Bitis.AddDays(14));
        _o.Dersler.Kaydet(engel);

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Dersler.HaftalikPlanla(YeniDers(kurs, _o.Salon, 10), 4));
        Assert.Single(_o.Dersler.Listele());
        Assert.Equal(4, _o.Dersler.HaftalikPlanla(YeniDers(kurs, _o.Oda, 10), 4).Count);
    }

    [Fact]
    public void Yoklama_dersi_yapildi_yapar_ve_yeniden_duzenlenebilir()
    {
        var kurs = _o.KursEkle(new GrupKursu());
        var ogrenci = _o.OgrenciEkle();
        _o.Kayitlar.KayitYap(ogrenci.Id, kurs.Id, Gun);
        var ders = YeniDers(kurs, _o.Salon, 10);
        _o.Dersler.Kaydet(ders);

        var liste = _o.Dersler.YoklamaListesi(ders.Id);
        Assert.Single(liste).Katildi = true;
        _o.Dersler.YoklamaKaydet(ders.Id, liste);

        var ikinci = Assert.Single(_o.Dersler.YoklamaListesi(ders.Id));
        Assert.True(ikinci.Id > 0 && ikinci.Katildi);
        ikinci.GelisimNotu = "İyi gidiyor";
        _o.Dersler.YoklamaKaydet(ders.Id, [ikinci]);
        Assert.Equal("İyi gidiyor", Assert.Single(_o.Dersler.YoklamaListesi(ders.Id)).GelisimNotu);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Dersler.Sil(ders.Id));
    }

    [Fact]
    public void Kaydi_olan_ogrenci_ve_kurs_silinemez()
    {
        var kurs = _o.KursEkle(new GrupKursu());
        var ogrenci = _o.OgrenciEkle();
        _o.Kayitlar.KayitYap(ogrenci.Id, kurs.Id, Gun);
        Assert.Throws<IsKuraliIstisnasi>(() => new OgrenciServisi(_o.Veritabani).Sil(ogrenci.Id));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kurslar.Sil(kurs.Id));
    }

    [Fact]
    public void Giris_ve_son_yonetici_kurali()
    {
        var servis = new KullaniciServisi(_o.Veritabani);
        Assert.True(servis.IlkKurulumGerekliMi());
        var yonetici = new Kullanici { KullaniciAdi = "Mudur", AdSoyad = "Kurs Müdürü", Rol = KullaniciRolu.Yonetici };
        yonetici.ParolaBelirle("deneme-parolasi");
        servis.Kaydet(yonetici);

        Assert.Equal(yonetici.Id, servis.GirisYap("MUDUR", "deneme-parolasi").Id);
        Assert.Throws<IsKuraliIstisnasi>(() => servis.GirisYap("mudur", "yanlis"));
        Assert.Throws<IsKuraliIstisnasi>(() => servis.Sil(yonetici.Id));
    }

    [Fact]
    public void Ornek_veri_kurallara_uyar_ve_panel_sayilari_tutarli()
    {
        using var temiz = new BosVeritabani();
        OrnekVeri.Yukle(temiz.Veritabani, DateTime.Now);
        var odemeler = new OdemeServisi(temiz.Veritabani);
        var ozet = new PanelServisi(temiz.Veritabani, odemeler).OzetGetir();

        Assert.Equal(18, ozet.AktifOgrenci);
        Assert.Equal(8, ozet.AktifKurs);
        Assert.Equal(6, ozet.SonAylarGelir.Count);
        Assert.Equal(odemeler.Gecikenler().Sum(g => g.Geciken), ozet.GecikenToplam);
        Assert.InRange(ozet.DevamOrani, 0.7m, 1m);
    }

    private static Ders YeniDers(Kurs kurs, Derslik derslik, int saat) => new()
    {
        KursId = kurs.Id, DerslikId = derslik.Id, Baslangic = Gun.AddHours(saat), Bitis = Gun.AddHours(saat + 1)
    };

    private sealed class BosVeritabani : IDisposable
    {
        private readonly string _dosya = Path.Combine(Path.GetTempPath(), $"muzikkursu-ornek-{Guid.NewGuid():N}.db");
        public Veritabani Veritabani { get; }
        public BosVeritabani() { Veritabani = new Veritabani(_dosya); Veritabani.Hazirla(); }
        public void Dispose() { Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools(); File.Delete(_dosya); }
    }
}
