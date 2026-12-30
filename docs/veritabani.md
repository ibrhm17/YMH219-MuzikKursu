# Veritabanı tasarımı

SQLite veritabanında 10 tablo ve aralarında 10 ilişki vardır. Tablolar, program ilk açıldığında Entity Framework Core tarafından oluşturulur.

```mermaid
erDiagram
    Enstrumanlar ||--o{ Egitmenler : "branş"
    Enstrumanlar ||--o{ Kurslar : "öğretilir"
    Egitmenler ||--o{ Kurslar : "verir"
    Ogrenciler ||--o{ Kayitlar : "yaptırır"
    Kurslar ||--o{ Kayitlar : "alır"
    Kayitlar ||--o{ Odemeler : "ödenir"
    Kurslar ||--o{ Dersler : "planlanır"
    Derslikler ||--o{ Dersler : "yapılır"
    Dersler ||--o{ Yoklamalar : "alınır"
    Ogrenciler ||--o{ Yoklamalar : "katılır"

    Ogrenciler { int Id PK
        string Ad
        string Soyad
        string Telefon
        date DogumTarihi
        int Seviye
        string VeliAdi
        string VeliTelefon }
    Egitmenler { int Id PK
        string Ad
        string Soyad
        int EnstrumanId FK
        decimal SaatlikUcret }
    Enstrumanlar { int Id PK
        string Ad UK
        int Kategori }
    Derslikler { int Id PK
        string Ad UK
        int Kapasite }
    Kurslar { int Id PK
        string KursTuru
        string Ad
        int EnstrumanId FK
        int EgitmenId FK
        int SureAy
        decimal AylikUcret
        int AzamiKisi }
    Kayitlar { int Id PK
        int OgrenciId FK
        int KursId FK
        date BaslangicTarihi
        decimal ToplamUcret
        decimal IndirimOrani
        int Durum }
    Odemeler { int Id PK
        int KayitId FK
        decimal Tutar
        date Tarih
        int Yontem }
    Dersler { int Id PK
        int KursId FK
        int DerslikId FK
        datetime Baslangic
        datetime Bitis
        int Durum }
    Yoklamalar { int Id PK
        int DersId FK
        int OgrenciId FK
        bool Katildi
        string GelisimNotu }
    Kullanicilar { int Id PK
        string KullaniciAdi UK
        string ParolaOzeti
        string ParolaTuzu
        int Rol }
```

## Tasarım kararları

- **Bireysel ve grup kursları tek tabloda durur.** Türü `KursTuru` sütunu belirler (table per hierarchy). Kod tarafında `BireyselKurs` ve `GrupKursu` sınıflarına dönüşür.
- **Kayıttaki ücret kopyalanır.** Kursun fiyatı sonradan değişse bile eski kayıtların borcu değişmez.
- **Borç tabloda tutulmaz.** Ödemelerden hesaplandığı için iki yerde farklı değer oluşamaz.
- **Bağlı kayıtlar silinmez.** Kaydı olan öğrenci veya ödemesi olan kayıt silinemez; yalnızca silinen dersin yoklamaları birlikte silinir.
- **Bir öğrencinin aynı derste iki yoklaması olamaz.** `DersId` ve `OgrenciId` birlikte benzersizdir.
