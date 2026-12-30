using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.WinForms.Raporlar;

/// <summary>Öğrenciye verilen tek sayfalık tahsilat makbuzu. Mali belge yerine geçmez.</summary>
public sealed class OdemeMakbuzu : KursRaporu
{
    private const float SatirYuksekligi = 30;

    public OdemeMakbuzu(Odeme odeme) : base("Tahsilat makbuzu", yatay: false)
    {
        var kayit = odeme.Kayit!;
        (string Baslik, string Deger)[] satirlar =
        [
            ("Makbuz no", odeme.MakbuzNo),
            ("Tarih", $"{odeme.Tarih:dd.MM.yyyy}"),
            ("Öğrenci", kayit.Ogrenci!.AdSoyad),
            ("Kurs", kayit.Kurs!.Ad),
            ("Ödeme yöntemi", odeme.Yontem.Metin()),
            ("Açıklama", odeme.Aciklama ?? "Yok"),
            ("Toplam kurs ücreti", $"{kayit.ToplamUcret:N2} TL"),
            ("Bugüne kadar ödenen", $"{kayit.OdenenTutar:N2} TL"),
            ("Kalan borç", $"{kayit.KalanBorc:N2} TL")
        ];

        var y = 10f;
        foreach (var (baslik, deger) in satirlar)
        {
            Govde.Controls.Add(Yazi(baslik, 0, y, 220, SatirYuksekligi, 11, renk: Color.DimGray));
            Govde.Controls.Add(Yazi(deger, 220, y, Genislik - 220, SatirYuksekligi, 11));
            y += SatirYuksekligi;
        }

        var tutar = Yazi($"Alınan tutar: {odeme.Tutar:N2} TL", 0, y + 15, Genislik, 50, 16, kalin: true, renk: Color.White);
        tutar.BackColor = AnaRenk;
        tutar.TextAlignment = TextAlignment.MiddleCenter;
        Govde.Controls.Add(tutar);
        Govde.Controls.Add(Yazi("Teslim alan (imza)", Genislik - 220, y + 95, 220, 25, 10, renk: Color.DimGray));
        Govde.Controls.Add(Yazi("Bilgi amaçlıdır, fatura yerine geçmez.", 0, y + 95, 400, 25, 9, renk: Color.DimGray));
        Govde.HeightF = y + 130;
    }
}
