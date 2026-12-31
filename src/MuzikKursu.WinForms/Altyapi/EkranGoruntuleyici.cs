using System.Drawing.Imaging;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.Data;
using MuzikKursu.WinForms.Formlar;
using MuzikKursu.WinForms.Moduller;
using MuzikKursu.WinForms.Raporlar;

namespace MuzikKursu.WinForms.Altyapi;

/// <summary>
/// "MuzikKursu.exe --ekran-goruntusu klasor" komutu: geçici veritabanında örnek veriyle bütün ekranları açar,
/// resimlerini ve örnek PDF'leri klasöre yazar. README ve rapor resimleri böyle üretilir, asıl veriye dokunulmaz.
/// </summary>
internal static class EkranGoruntuleyici
{
    public static void Calistir(string klasor)
    {
        Directory.CreateDirectory(klasor);
        var gecici = Path.Combine(Path.GetTempPath(), $"muzikkursu-goruntu-{Guid.NewGuid():N}.db");
        var uygulama = new Uygulama(new Ayarlar(), gecici);
        using (var kurulum = new IlkKurulumFormu(uygulama)) Cek(kurulum, klasor, "ilk-kurulum");

        var yonetici = new Kullanici { KullaniciAdi = "yonetici", AdSoyad = "Örnek Yönetici", Rol = KullaniciRolu.Yonetici };
        yonetici.ParolaBelirle(Guid.NewGuid().ToString());
        uygulama.Kullanicilar.Kaydet(yonetici);
        uygulama.Oturum = yonetici;
        OrnekVeri.Yukle(uygulama.Veritabani, DateTime.Now);

        using (var giris = new GirisFormu(uygulama)) Cek(giris, klasor, "giris");
        using var ana = new AnaForm(uygulama);
        ana.Show();
        foreach (var tur in ana.ModulTurleri)
        {
            ana.Ac(tur);
            Cek(ana, klasor, tur.Name.Replace("Modulu", "").ToLowerInvariant());
        }

        var ogrenci = uygulama.Ogrenciler.Listele()[0];
        var kurs = uygulama.Kurslar.Listele().First(k => k.BosYer > 0 && k.Kayitlar.All(y => y.OgrenciId != ogrenci.Id));
        var ders = uygulama.Dersler.Listele().First(d => d.Durum == DersDurumu.Yapildi);
        using (var form = new OgrenciFormu(uygulama, ogrenci.Id)) Cek(form, klasor, "form-ogrenci");
        using (var form = new EgitmenFormu(uygulama, null)) Cek(form, klasor, "form-egitmen");
        using (var form = new KursFormu(uygulama, null)) Cek(form, klasor, "form-kurs");
        using (var form = new KayitFormu(uygulama)) { form.OrnekSec(ogrenci.Id, kurs.Id); Cek(form, klasor, "form-kayit"); }
        using (var form = new OdemeFormu(uygulama, uygulama.Odemeler.Gecikenler()[0].KayitId)) Cek(form, klasor, "form-odeme");
        using (var form = new DersFormu(uygulama, null)) Cek(form, klasor, "form-ders");
        using (var form = new YoklamaFormu(uygulama, ders.Id, ders.Kurs!.Ad)) Cek(form, klasor, "form-yoklama");
        using (var form = new AyarlarFormu(uygulama.Ayarlar)) Cek(form, klasor, "form-ayarlar");
        using (var form = new EnstrumanFormu(uygulama, null)) Cek(form, klasor, "form-enstruman");
        using (var form = new DerslikFormu(uygulama, null)) Cek(form, klasor, "form-derslik");
        using (var form = new KullaniciFormu(uygulama, null)) Cek(form, klasor, "form-kullanici");

        using (var modul = new OgrenciModulu(uygulama))
        using (var rapor = modul.RaporOlustur()) rapor.ExportToPdf(Path.Combine(klasor, "rapor-ogrenciler.pdf"));
        using (var makbuz = new OdemeMakbuzu(uygulama.Odemeler.MakbuzIcinGetir(uygulama.Odemeler.Listele()[0].Id)))
            makbuz.ExportToPdf(Path.Combine(klasor, "rapor-makbuz.pdf"));
    }

    private static void Cek(Form form, string klasor, string ad)
    {
        if (!form.Visible) form.Show();
        form.Activate();
        for (var i = 0; i < 15; i++) { Application.DoEvents(); Thread.Sleep(40); } // animasyonlar bitsin
        using var resim = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(resim, new Rectangle(Point.Empty, form.Size));
        resim.Save(Path.Combine(klasor, ad + ".png"), ImageFormat.Png);
    }
}
