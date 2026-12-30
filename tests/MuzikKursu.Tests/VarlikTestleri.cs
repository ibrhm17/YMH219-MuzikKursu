using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Tests;

public class VarlikTestleri
{
    [Theory]
    [InlineData("0532 123 45 67")]
    [InlineData("+90 532 123 45 67")]
    [InlineData("5321234567")]
    public void Telefon_hangi_bicimde_yazilirsa_yazilsin_10_haneli_saklanir(string girilen) =>
        Assert.Equal("5321234567", new Ogrenci { Telefon = girilen }.Telefon);

    [Fact]
    public void Resit_olmayan_ogrencide_veli_zorunlu()
    {
        var ogrenci = new Ogrenci { Ad = "Ada", Soyad = "Yılmaz", Telefon = "5321234567", DogumTarihi = DateTime.Today.AddYears(-10) };
        Assert.Contains(ogrenci.Dogrula(), h => h.Contains("veli"));

        ogrenci.VeliAdi = "Ayşe Yılmaz";
        ogrenci.VeliTelefon = "0532 765 43 21";
        Assert.Empty(ogrenci.Dogrula());
    }

    [Fact]
    public void Yas_dogum_gunu_gelmeden_artmaz()
    {
        var ogrenci = new Ogrenci { DogumTarihi = new DateTime(2010, 6, 15) };
        Assert.Equal(15, ogrenci.YasHesapla(new DateTime(2026, 6, 14)));
        Assert.Equal(16, ogrenci.YasHesapla(new DateTime(2026, 6, 15)));
    }

    [Fact]
    public void Kurs_ucreti_ture_gore_hesaplanir()
    {
        Kurs bireysel = new BireyselKurs { AylikUcret = 1000, SureAy = 6 };
        Kurs uzunGrup = new GrupKursu { AylikUcret = 1000, SureAy = 6 };
        Kurs kisaGrup = new GrupKursu { AylikUcret = 1000, SureAy = 3 };

        Assert.Equal(6000, bireysel.ToplamUcretHesapla());
        Assert.Equal(5400, uzunGrup.ToplamUcretHesapla()); // %10 uzun dönem indirimi
        Assert.Equal(3000, kisaGrup.ToplamUcretHesapla());
        Assert.Equal(1, bireysel.Kontenjan);
    }

    [Fact]
    public void Geciken_borc_vadesi_gelen_taksitlerden_hesaplanir()
    {
        var kurs = new BireyselKurs { AylikUcret = 1000, SureAy = 3 };
        var kayit = Kayit.Olustur(new Ogrenci(), kurs, new DateTime(2026, 1, 10));

        Assert.Equal(0, kayit.GecikenBorc(new DateTime(2026, 1, 9)));
        Assert.Equal(1000, kayit.GecikenBorc(new DateTime(2026, 1, 10)));
        kayit.Odemeler.Add(new Odeme { Tutar = 1000 });
        Assert.Equal(1000, kayit.GecikenBorc(new DateTime(2026, 2, 10)));
        Assert.Equal(2000, kayit.GecikenBorc(new DateTime(2027, 1, 1)));
    }

    [Fact]
    public void Iptal_edilen_kayit_yeniden_dondurulamaz()
    {
        var kayit = Kayit.Olustur(new Ogrenci(), new BireyselKurs { AylikUcret = 1000 }, DateTime.Today);
        kayit.Dondur();
        kayit.IptalEt();
        Assert.Equal(0, kayit.KalanBorc);
        Assert.Throws<IsKuraliIstisnasi>(kayit.Dondur);
    }

    [Fact]
    public void Arka_arkaya_gelen_dersler_cakismaz()
    {
        var gun = new DateTime(2026, 5, 4);
        var ilk = new Ders { Baslangic = gun.AddHours(10), Bitis = gun.AddHours(11) };
        var sonraki = new Ders { Baslangic = gun.AddHours(11), Bitis = gun.AddHours(12) };
        var ortusen = new Ders { Baslangic = gun.AddHours(10.5), Bitis = gun.AddHours(11.5) };

        Assert.False(ilk.CakisiyorMu(sonraki));
        Assert.True(ilk.CakisiyorMu(ortusen));
        ortusen.Durum = DersDurumu.Iptal;
        Assert.False(ilk.CakisiyorMu(ortusen));
    }

    [Fact]
    public void Hakedis_yalnizca_yapilan_dersleri_sayar()
    {
        var gun = new DateTime(2026, 5, 4, 10, 0, 0);
        var egitmen = new Egitmen { SaatlikUcret = 400 };
        Ders[] dersler =
        [
            new() { Baslangic = gun, Bitis = gun.AddMinutes(90), Durum = DersDurumu.Yapildi },
            new() { Baslangic = gun, Bitis = gun.AddMinutes(60), Durum = DersDurumu.Planlandi }
        ];
        Assert.Equal(600, egitmen.HakedisHesapla(dersler));
    }

    [Fact]
    public void Parola_ozetlenir_ve_dogrulanir()
    {
        var kullanici = new Kullanici { KullaniciAdi = "deneme", AdSoyad = "Deneme" };
        kullanici.ParolaBelirle("uzun-bir-parola");
        Assert.DoesNotContain("uzun", kullanici.ParolaOzeti);
        Assert.True(kullanici.ParolaDogruMu("uzun-bir-parola"));
        Assert.False(kullanici.ParolaDogruMu("baska-parola"));
        Assert.Throws<DogrulamaIstisnasi>(() => kullanici.ParolaBelirle("kisa"));
    }
}
