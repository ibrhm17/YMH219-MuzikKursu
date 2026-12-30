using System.Collections;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace MuzikKursu.WinForms.Raporlar;

/// <summary>Bir sütunun hem ekrandaki ızgarada hem PDF raporunda kullanılan tanımı.</summary>
public record SutunTanimi(string Alan, string Baslik, int Genislik, string? Bicim = null, bool Toplam = false);

/// <summary>Bütün PDF raporlarının ortak kâğıdı, yazı tipi, başlığı ve alt bilgisi.</summary>
public abstract class KursRaporu : XtraReport
{
    protected const string YaziTipi = "Segoe UI";
    private const int UstBosluk = 90; // deneme sürümünün üst yazısı başlığın üstüne binmesin
    protected static readonly Color AnaRenk = Color.FromArgb(47, 111, 143);

    protected KursRaporu(string baslik, bool yatay)
    {
        DisplayName = baslik;
        PaperKind = DXPaperKind.A4;
        Landscape = yatay;
        Margins = new DXMargins(50, 50, UstBosluk, 50);
        Genislik = (yatay ? 1169 : 827) - 100;

        Bands.Add(new TopMarginBand { HeightF = UstBosluk });
        Bands.Add(Govde);

        var ust = new ReportHeaderBand { HeightF = 75 };
        ust.Controls.Add(Yazi(baslik, 0, 0, Genislik, 34, 18, kalin: true, renk: AnaRenk));
        ust.Controls.Add(Yazi($"Müzik Kursu Otomasyonu, {DateTime.Now:dd.MM.yyyy HH:mm}", 0, 36, Genislik, 20, 9, renk: Color.DimGray));
        Bands.Add(ust);

        var alt = new BottomMarginBand { HeightF = 50 };
        alt.Controls.Add(new XRPageInfo
        {
            PageInfo = PageInfo.NumberOfTotal, TextFormatString = "Sayfa {0} / {1}", TextAlignment = TextAlignment.TopRight,
            BoundsF = new RectangleF(0, 5, Genislik, 20), Font = new DXFont(YaziTipi, 8), ForeColor = Color.DimGray
        });
        Bands.Add(alt);
    }

    protected DetailBand Govde { get; } = new();
    protected int Genislik { get; }

    protected static XRLabel Yazi(string metin, float x, float y, float genislik, float yukseklik, float boyut, bool kalin = false, Color? renk = null) => new()
    {
        Text = metin, BoundsF = new RectangleF(x, y, genislik, yukseklik),
        Font = new DXFont(YaziTipi, boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
        ForeColor = renk ?? Color.Black, TextAlignment = TextAlignment.MiddleLeft, CanGrow = true
    };
}

/// <summary>Herhangi bir listeyi, sütun tanımlarına bakarak tablo biçiminde PDF'e döker.</summary>
public sealed class ListeRaporu : KursRaporu
{
    public ListeRaporu(string baslik, IReadOnlyList<SutunTanimi> sutunlar, IEnumerable satirlar) : base(baslik, yatay: true)
    {
        DataSource = satirlar;

        var baslikBandi = new PageHeaderBand { HeightF = 28 };
        baslikBandi.Controls.Add(Tablo(sutunlar, 28, (hucre, sutun) =>
        {
            hucre.Text = sutun.Baslik;
            hucre.BackColor = AnaRenk;
            hucre.ForeColor = Color.White;
            hucre.Font = new DXFont(YaziTipi, 9, DXFontStyle.Bold);
        }));
        Bands.Add(baslikBandi);

        Govde.HeightF = 24;
        Govde.Controls.Add(Tablo(sutunlar, 24, (hucre, sutun) =>
        {
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{sutun.Alan}]"));
            if (sutun.Bicim is not null) hucre.TextFormatString = $"{{0:{sutun.Bicim}}}";
            hucre.Borders = BorderSide.Bottom;
            hucre.BorderColor = Color.Gainsboro;
        }));

        if (!sutunlar.Any(s => s.Toplam)) return;
        var toplamBandi = new ReportFooterBand { HeightF = 30 };
        toplamBandi.Controls.Add(Tablo(sutunlar, 30, (hucre, sutun) =>
        {
            hucre.Font = new DXFont(YaziTipi, 9, DXFontStyle.Bold);
            if (!sutun.Toplam) return;
            hucre.Summary = new XRSummary { Running = SummaryRunning.Report };
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"sumSum([{sutun.Alan}])"));
            hucre.TextFormatString = $"{{0:{sutun.Bicim ?? "n2"}}}";
        }));
        Bands.Add(toplamBandi);
    }

    private XRTable Tablo(IReadOnlyList<SutunTanimi> sutunlar, float yukseklik, Action<XRTableCell, SutunTanimi> bicimle)
    {
        var tablo = new XRTable { BoundsF = new RectangleF(0, 0, Genislik, yukseklik), Font = new DXFont(YaziTipi, 9) };
        tablo.BeginInit();
        var satir = new XRTableRow { HeightF = yukseklik };
        foreach (var sutun in sutunlar)
        {
            var hucre = new XRTableCell
            {
                Weight = sutun.Genislik, Padding = new PaddingInfo(5, 5, 2, 2),
                TextAlignment = sutun.Bicim is not null && sutun.Bicim.StartsWith('n') ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
            };
            bicimle(hucre, sutun);
            satir.Cells.Add(hucre);
        }
        tablo.Rows.Add(satir);
        tablo.EndInit();
        return tablo;
    }
}
