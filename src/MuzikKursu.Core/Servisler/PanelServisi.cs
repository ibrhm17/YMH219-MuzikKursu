using System.Globalization;
using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Modeller;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

/// <summary>Ana paneldeki sayıları ve grafik verilerini hazırlar.</summary>
public class PanelServisi(IIsBirimiFabrikasi fabrika, OdemeServisi odemeler, TimeProvider? saat = null)
{
    private const int GrafikAySayisi = 6;
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;

    public PanelOzeti OzetGetir()
    {
        var bugun = _saat.GetLocalNow().Date;
        var yarin = bugun.AddDays(1);
        var buAy = new DateTime(bugun.Year, bugun.Month, 1);
        var ilkAy = buAy.AddMonths(1 - GrafikAySayisi);

        using var birim = fabrika.Olustur();
        var kayitlar = birim.Depo<Kayit>().Listele(k => k.Durum == KayitDurumu.Aktif, "Kurs.Enstruman");
        var tahsilat = birim.Depo<Odeme>().Listele(o => o.Tarih >= ilkAy)
            .GroupBy(o => new DateTime(o.Tarih.Year, o.Tarih.Month, 1))
            .ToDictionary(g => g.Key, g => g.Sum(o => o.Tutar));
        var yoklamalar = birim.Depo<Yoklama>().Listele();

        return new PanelOzeti(
            AktifOgrenci: kayitlar.Select(k => k.OgrenciId).Distinct().Count(),
            AktifKurs: birim.Depo<Kurs>().Listele(k => k.Aktif).Count,
            BugunkuDers: birim.Depo<Ders>().Listele(d => d.Baslangic >= bugun && d.Baslangic < yarin && d.Durum != DersDurumu.Iptal).Count,
            BuAyGelir: tahsilat.GetValueOrDefault(buAy),
            GecikenToplam: odemeler.Gecikenler().Sum(g => g.Geciken),
            DevamOrani: yoklamalar.Count == 0 ? 0 : (decimal)yoklamalar.Count(y => y.Katildi) / yoklamalar.Count,
            SonAylarGelir: [.. Enumerable.Range(0, GrafikAySayisi)
                .Select(i => ilkAy.AddMonths(i))
                .Select(ay => new AylikGelir(ay.ToString("MMM yy", Turkce), tahsilat.GetValueOrDefault(ay)))],
            Dagilim: [.. kayitlar.GroupBy(k => k.Kurs!.Enstruman!.Ad)
                .Select(g => new EnstrumanDagilimi(g.Key, g.Select(k => k.OgrenciId).Distinct().Count()))
                .OrderByDescending(d => d.OgrenciSayisi).ThenBy(d => d.Enstruman)]);
    }
}
