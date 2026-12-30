using System.Diagnostics;
using System.Reflection;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using MuzikKursu.Core.Istisnalar;

namespace MuzikKursu.WinForms.Altyapi;

/// <summary>Ekranların ortak yardımcıları: hata mesajları, onay, simge ve dosya kaydetme.</summary>
public static class Arayuz
{
    public const string ProgramAdi = "Müzik Kursu Otomasyonu";
    private static readonly Dictionary<string, SvgImage> Simgeler = [];

    /// <summary>İşlemi çalıştırır; beklenen hataları kullanıcıya anlaşılır biçimde gösterir.</summary>
    /// <returns>İşlem hatasız bittiyse true.</returns>
    public static bool Dene(IWin32Window sahip, Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception hata)
        {
            HataGoster(sahip, hata);
            return false;
        }
    }

    public static void HataGoster(IWin32Window? sahip, Exception hata)
    {
        if (hata is MuzikKursuIstisnasi)
        {
            var simge = hata is VeriErisimIstisnasi ? MessageBoxIcon.Error : MessageBoxIcon.Warning;
            XtraMessageBox.Show(sahip, hata.Message, ProgramAdi, MessageBoxButtons.OK, simge);
            return;
        }
        Trace.TraceError(hata.ToString());
        XtraMessageBox.Show(sahip, $"Beklenmeyen bir hata oluştu:\n{hata.Message}", ProgramAdi, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Onay(IWin32Window sahip, string soru) =>
        XtraMessageBox.Show(sahip, soru, ProgramAdi, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static void Bilgi(IWin32Window sahip, string mesaj) =>
        XtraMessageBox.Show(sahip, mesaj, ProgramAdi, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static SvgImage Simge(string ad)
    {
        if (Simgeler.TryGetValue(ad, out var simge)) return simge;
        using var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Simge.{ad}")
            ?? throw new InvalidOperationException($"Simge bulunamadı: {ad}");
        return Simgeler[ad] = SvgImage.FromStream(akis);
    }

    /// <summary>Kullanıcıya dosya yolu sorar, yazma işlemini çalıştırır ve isterse dosyayı açar.</summary>
    public static void DosyaKaydet(IWin32Window sahip, string onerilenAd, string uzanti, Action<string> yaz)
    {
        using var pencere = new XtraSaveFileDialog
        {
            FileName = $"{onerilenAd} {DateTime.Now:yyyy-MM-dd}.{uzanti}",
            Filter = $"{uzanti.ToUpperInvariant()} dosyası (*.{uzanti})|*.{uzanti}",
            DefaultExt = uzanti
        };
        if (pencere.ShowDialog(sahip) != DialogResult.OK) return;

        if (Dene(sahip, () => yaz(pencere.FileName)) && Onay(sahip, "Dosya kaydedildi. Şimdi açılsın mı?"))
            Dene(sahip, () => Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true }));
    }
}
