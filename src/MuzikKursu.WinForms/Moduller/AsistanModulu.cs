using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;

namespace MuzikKursu.WinForms.Moduller;

/// <summary>Yapay zeka asistanı: serbest soru, öğrenciye kurs önerisi ve veliye gelişim özeti.</summary>
public sealed class AsistanModulu : ModulTemel
{
    private readonly MemoEdit _konusma = new() { Dock = DockStyle.Fill, ReadOnly = true, TabStop = false };
    private readonly MemoEdit _soru = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _gonder = new() { Text = "Gönder", Dock = DockStyle.Right, Width = 110 };
    private readonly LookUpEdit _ogrenci = new() { Width = 260, Location = new Point(70, 10) };
    private readonly SimpleButton _oner = new() { Text = "Kurs öner", Location = new Point(345, 8), Size = new Size(110, 28) };
    private readonly SimpleButton _ozetle = new() { Text = "Gelişim özeti yaz", Location = new Point(463, 8), Size = new Size(140, 28) };
    private CancellationTokenSource? _istek;

    public AsistanModulu(Uygulama uygulama) : base(uygulama)
    {
        _konusma.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        _soru.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        _soru.Properties.NullValuePrompt = "Örnek: Yeni başlayan bir yetişkin için boş yeri olan hangi kurslar var? (Ctrl+Enter ile gönder)";

        _ogrenci.Properties.DisplayMember = "AdSoyad";
        _ogrenci.Properties.ValueMember = "Id";
        _ogrenci.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", ""));
        _ogrenci.Properties.ShowHeader = _ogrenci.Properties.ShowFooter = false;
        _ogrenci.Properties.NullText = "Öğrenci seçin";

        var ust = new PanelControl { Dock = DockStyle.Top, Height = 46, BorderStyle = BorderStyles.NoBorder };
        ust.Controls.AddRange([new LabelControl { Text = "Öğrenci", Location = new Point(12, 14) }, _ogrenci, _oner, _ozetle]);
        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 90, Padding = new Padding(8), BorderStyle = BorderStyles.NoBorder };
        alt.Controls.Add(_soru);
        alt.Controls.Add(_gonder);
        Controls.Add(_konusma);
        Controls.Add(ust);
        Controls.Add(alt);

        _gonder.Click += async (_, _) => await SoruyuGonder();
        _soru.KeyDown += async (_, e) =>
        {
            if (!e.Control || e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await SoruyuGonder();
        };
        _oner.Click += async (_, _) =>
        {
            if (OgrenciSecili() is { } id) await Sor($"{_ogrenci.Text} için kurs öner.", iptal => Uygulama.Asistan.KursOnerAsync(id, _soru.Text, iptal));
        };
        _ozetle.Click += async (_, _) =>
        {
            if (OgrenciSecili() is { } id) await Sor($"{_ogrenci.Text} için gelişim özeti yaz.", iptal => Uygulama.Asistan.GelisimOzetiAsync(id, iptal));
        };
        Karsila();
    }

    public override string Baslik => "Yapay zeka asistanı";

    public override IEnumerable<ModulIslemi> EkIslemler =>
    [
        new("Yeni sohbet", "asistan", () => { Uygulama.Asistan.YeniSohbet(); Karsila(); }),
        new("Asistan ayarları", "ayar", () => { using var form = new AyarlarFormu(Uygulama.Ayarlar); form.ShowDialog(this); })
    ];

    public override void Yenile() => _ogrenci.Properties.DataSource = Uygulama.Ogrenciler.Listele();

    protected override void Dispose(bool disposing)
    {
        if (disposing) _istek?.Cancel();
        base.Dispose(disposing);
    }

    private void Karsila() => _konusma.Text =
        "Kurslar, ücretler, boş yerler ve genel durum hakkında soru sorabilirsiniz.\r\n" +
        "Öğrenci adı ve iletişim bilgileri yapay zekaya gönderilmez. Yanıtlar hatalı olabilir, önemli bilgileri listelerden kontrol edin.\r\n";

    private async Task SoruyuGonder()
    {
        var soru = _soru.Text;
        if (string.IsNullOrWhiteSpace(soru) || !_gonder.Enabled) return;
        if (await Sor(soru.Trim(), iptal => Uygulama.Asistan.SorAsync(soru, iptal)) && !IsDisposed) _soru.Text = "";
    }

    private async Task<bool> Sor(string baslik, Func<CancellationToken, Task<string>> istek)
    {
        Mesgul(true);
        using var iptal = _istek = new CancellationTokenSource();
        try
        {
            var yanit = await istek(iptal.Token);
            if (IsDisposed) return false;
            Yaz("Siz", baslik);
            Yaz(Uygulama.Asistan.ServisAdi, yanit);
            return true;
        }
        catch (OperationCanceledException) { return false; }
        catch (Exception hata)
        {
            if (!IsDisposed) Arayuz.HataGoster(this, hata);
            return false;
        }
        finally
        {
            _istek = null;
            if (!IsDisposed) Mesgul(false);
        }
    }

    private void Mesgul(bool durum)
    {
        _gonder.Enabled = _oner.Enabled = _ozetle.Enabled = !durum;
        _gonder.Text = durum ? "Yanıtlanıyor" : "Gönder";
    }

    private void Yaz(string kim, string metin)
    {
        _konusma.Text += $"\r\n{kim}:\r\n{metin.ReplaceLineEndings("\r\n")}\r\n";
        _konusma.SelectionStart = _konusma.Text.Length;
        _konusma.ScrollToCaret();
    }

    private int? OgrenciSecili()
    {
        if (_ogrenci.EditValue is int id) return id;
        Arayuz.Bilgi(this, "Önce bir öğrenci seçin.");
        return null;
    }
}
