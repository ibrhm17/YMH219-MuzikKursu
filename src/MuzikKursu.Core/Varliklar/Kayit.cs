using MuzikKursu.Core.Istisnalar;

namespace MuzikKursu.Core.Varliklar;

/// <summary>
/// Bir öğrencinin bir kursa kaydı. Ücret ve durum dışarıdan doğrudan değiştirilemez;
/// yalnızca <see cref="Olustur"/> ve durum metotları üzerinden değişir (kapsülleme).
/// </summary>
public class Kayit : VarlikTemel
{
    private Kayit() { }

    public int OgrenciId { get; private set; }
    public Ogrenci? Ogrenci { get; set; }
    public int KursId { get; private set; }
    public Kurs? Kurs { get; set; }

    public DateTime BaslangicTarihi { get; private set; }
    public int SureAy { get; private set; }
    public decimal ToplamUcret { get; private set; }
    public decimal IndirimOrani { get; private set; }
    public string? IndirimAciklamasi { get; private set; }
    public KayitDurumu Durum { get; private set; } = KayitDurumu.Aktif;

    public List<Odeme> Odemeler { get; set; } = [];

    public DateTime BitisTarihi => BaslangicTarihi.AddMonths(SureAy);
    public decimal OdenenTutar => Odemeler.Sum(o => o.Tutar);
    public decimal KalanBorc => Durum == KayitDurumu.Iptal ? 0 : Math.Max(0, ToplamUcret - OdenenTutar);
    public decimal AylikTaksit => SureAy == 0 ? 0 : Math.Round(ToplamUcret / SureAy, 2);

    /// <summary>Dondurulan kaydın yeri korunur; iptal ve tamamlanan kayıt kontenjandan düşer.</summary>
    public bool YerTutuyorMu => Durum is KayitDurumu.Aktif or KayitDurumu.Dondurulmus;

    public static Kayit Olustur(Ogrenci ogrenci, Kurs kurs, DateTime baslangic, decimal indirimOrani = 0, string? indirimAciklamasi = null)
    {
        if (indirimOrani is < 0 or > 1)
            throw new DogrulamaIstisnasi("İndirim oranı 0 ile 1 arasında olmalı.");

        return new Kayit
        {
            OgrenciId = ogrenci.Id,
            KursId = kurs.Id,
            BaslangicTarihi = baslangic.Date,
            SureAy = kurs.SureAy,
            IndirimOrani = indirimOrani,
            IndirimAciklamasi = indirimAciklamasi,
            ToplamUcret = Math.Round(kurs.ToplamUcretHesapla() * (1 - indirimOrani), 2)
        };
    }

    /// <summary>Taksitler her ayın kayıt gününde peşin alınır. Verilen tarihe kadar ödenmiş olması gereken eksik tutar.</summary>
    public decimal GecikenBorc(DateTime tarih)
    {
        if (Durum != KayitDurumu.Aktif || tarih.Date < BaslangicTarihi) return 0;

        var vadesiGelen = 0;
        while (vadesiGelen < SureAy && BaslangicTarihi.AddMonths(vadesiGelen) <= tarih.Date) vadesiGelen++;

        var beklenen = vadesiGelen == SureAy ? ToplamUcret : AylikTaksit * vadesiGelen;
        return Math.Max(0, beklenen - OdenenTutar);
    }

    public void Dondur() => DurumDegistir(KayitDurumu.Dondurulmus, KayitDurumu.Aktif);
    public void Devam() => DurumDegistir(KayitDurumu.Aktif, KayitDurumu.Dondurulmus);
    public void Tamamla() => DurumDegistir(KayitDurumu.Tamamlandi, KayitDurumu.Aktif);
    public void IptalEt() => DurumDegistir(KayitDurumu.Iptal, KayitDurumu.Aktif, KayitDurumu.Dondurulmus);

    private void DurumDegistir(KayitDurumu yeni, params KayitDurumu[] izinliler)
    {
        if (!izinliler.Contains(Durum))
            throw new IsKuraliIstisnasi($"\"{Durum.Metin()}\" durumundaki kayıt \"{yeni.Metin()}\" yapılamaz.");
        Durum = yeni;
    }
}
