using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;

namespace MuzikKursu.WinForms;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = turkce;
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = turkce;

        ApplicationConfiguration.Initialize();
        TurkceMetinler.Etkinlestir();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9f);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        if (args is ["--ekran-goruntusu", var klasor])
        {
            try { EkranGoruntuleyici.Calistir(klasor); return 0; }
            catch (Exception hata) { File.WriteAllText(Path.Combine(klasor, "hata.txt"), hata.ToString()); return 1; }
        }

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Arayuz.HataGoster(Form.ActiveForm, e.Exception);

        try
        {
            var uygulama = new Uygulama(Ayarlar.Yukle());
            using (DuzenlemeFormu giris = uygulama.Kullanicilar.IlkKurulumGerekliMi() ? new IlkKurulumFormu(uygulama) : new GirisFormu(uygulama))
                if (giris.ShowDialog() != DialogResult.OK) return 0;
            Application.Run(new AnaForm(uygulama));
            return 0;
        }
        catch (Exception hata)
        {
            Arayuz.HataGoster(null, hata);
            return 1;
        }
    }
}
