namespace MuzikKursu.Core.Varliklar;

public enum Seviye { Baslangic = 1, Orta = 2, Ileri = 3 }

public enum EnstrumanKategorisi { Telli = 1, Tuslu = 2, Uflemeli = 3, Vurmali = 4, Vokal = 5 }

public enum KayitDurumu { Aktif = 1, Dondurulmus = 2, Tamamlandi = 3, Iptal = 4 }

public enum DersDurumu { Planlandi = 1, Yapildi = 2, Iptal = 3 }

public enum OdemeYontemi { Nakit = 1, KrediKarti = 2, Havale = 3 }

public enum KullaniciRolu { Yonetici = 1, Sekreter = 2 }

/// <summary>Enum değerlerinin ekranda görünecek Türkçe karşılıkları.</summary>
public static class EnumMetinleri
{
    private static readonly Dictionary<Enum, string> Metinler = new()
    {
        [Seviye.Baslangic] = "Başlangıç", [Seviye.Orta] = "Orta", [Seviye.Ileri] = "İleri",
        [EnstrumanKategorisi.Telli] = "Telli", [EnstrumanKategorisi.Tuslu] = "Tuşlu",
        [EnstrumanKategorisi.Uflemeli] = "Üflemeli", [EnstrumanKategorisi.Vurmali] = "Vurmalı",
        [EnstrumanKategorisi.Vokal] = "Vokal",
        [KayitDurumu.Aktif] = "Aktif", [KayitDurumu.Dondurulmus] = "Donduruldu",
        [KayitDurumu.Tamamlandi] = "Tamamlandı", [KayitDurumu.Iptal] = "İptal",
        [DersDurumu.Planlandi] = "Planlandı", [DersDurumu.Yapildi] = "Yapıldı", [DersDurumu.Iptal] = "İptal",
        [OdemeYontemi.Nakit] = "Nakit", [OdemeYontemi.KrediKarti] = "Kredi kartı", [OdemeYontemi.Havale] = "Havale/EFT",
        [KullaniciRolu.Yonetici] = "Yönetici", [KullaniciRolu.Sekreter] = "Sekreter"
    };

    public static string Metin(this Enum deger) => Metinler.GetValueOrDefault(deger, deger.ToString());
}
