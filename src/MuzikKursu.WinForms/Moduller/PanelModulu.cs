using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Moduller;

/// <summary>Açılış ekranı: altı özet sayı ve iki grafik.</summary>
public sealed class PanelModulu : ModulTemel
{
    private readonly Dictionary<string, LabelControl> _degerler = [];
    private readonly ChartControl _gelir = Grafik("Aylık tahsilat (TL)");
    private readonly ChartControl _dagilim = Grafik("Enstrümana göre aktif öğrenci");

    public PanelModulu(Uygulama uygulama) : base(uygulama)
    {
        var kartlar = Tablo(6, DockStyle.Top);
        kartlar.Height = 110;
        foreach (var baslik in new[] { "Aktif öğrenci", "Açık kurs", "Bugünkü ders", "Bu ay tahsilat", "Geciken taksit", "Derslere katılım" })
            kartlar.Controls.Add(Kart(baslik));

        var grafikler = Tablo(2, DockStyle.Fill);
        grafikler.Controls.Add(_gelir);
        grafikler.Controls.Add(_dagilim);

        Controls.Add(grafikler);
        Controls.Add(kartlar);
    }

    public override string Baslik => "Panel";

    public override void Yenile()
    {
        var ozet = Uygulama.Panel.OzetGetir();
        _degerler["Aktif öğrenci"].Text = $"{ozet.AktifOgrenci}";
        _degerler["Açık kurs"].Text = $"{ozet.AktifKurs}";
        _degerler["Bugünkü ders"].Text = $"{ozet.BugunkuDers}";
        _degerler["Bu ay tahsilat"].Text = $"{ozet.BuAyGelir:N0} TL";
        _degerler["Geciken taksit"].Text = $"{ozet.GecikenToplam:N0} TL";
        _degerler["Geciken taksit"].Appearance.ForeColor = ozet.GecikenToplam > 0 ? Color.FromArgb(192, 57, 43) : Color.Empty;
        _degerler["Derslere katılım"].Text = $"%{ozet.DevamOrani * 100:N0}";

        Doldur(_gelir, ozet.SonAylarGelir.Select(a => (a.Ay, (double)a.Tutar)), Color.FromArgb(47, 111, 143), "{V:n0}");
        Doldur(_dagilim, ozet.Dagilim.Select(d => (d.Enstruman, (double)d.OgrenciSayisi)), Color.FromArgb(217, 130, 43), "{V:n0}");
    }

    private PanelControl Kart(string baslik)
    {
        var kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(6), BorderStyle = BorderStyles.Simple };
        var deger = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill, Text = "0" };
        deger.Appearance.Font = new Font("Segoe UI Semibold", 17);
        deger.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        var ad = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Bottom, Height = 34, Text = baslik };
        ad.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        ad.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
        kart.Controls.Add(deger);
        kart.Controls.Add(ad);
        _degerler[baslik] = deger;
        return kart;
    }

    private static TableLayoutPanel Tablo(int sutun, DockStyle yer)
    {
        var tablo = new TableLayoutPanel { Dock = yer, ColumnCount = sutun, RowCount = 1, Padding = new Padding(6) };
        for (var i = 0; i < sutun; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / sutun));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return tablo;
    }

    private static ChartControl Grafik(string baslik)
    {
        var grafik = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(6) };
        grafik.Titles.Add(new ChartTitle { Text = baslik, Font = new Font("Segoe UI", 12) });
        grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        return grafik;
    }

    private static void Doldur(ChartControl grafik, IEnumerable<(string Ad, double Deger)> noktalar, Color renk, string etiket)
    {
        var seri = new Series("Değer", ViewType.Bar) { LabelsVisibility = DevExpress.Utils.DefaultBoolean.True, ArgumentScaleType = ScaleType.Qualitative };
        foreach (var (ad, deger) in noktalar) seri.Points.Add(new SeriesPoint(ad, deger));
        seri.Label.TextPattern = etiket;
        var gorunum = (BarSeriesView)seri.View;
        gorunum.Color = renk;
        gorunum.BarWidth = 0.55;
        grafik.Series.Clear();
        grafik.Series.Add(seri);
        if (grafik.Diagram is XYDiagram eksen) eksen.AxisY.Label.TextPattern = "{V:n0}";
    }
}
