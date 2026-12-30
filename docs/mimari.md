# Sınıf yapısı ve mimari

```mermaid
flowchart LR
    UI["MuzikKursu.WinForms<br/>DevExpress ekranları"] --> Core["MuzikKursu.Core<br/>varlıklar ve iş kuralları"]
    UI --> Data["MuzikKursu.Data<br/>EF Core ve SQLite"]
    Data --> Core
    Test["MuzikKursu.Tests"] --> Data
```

`Core` hiçbir projeye bağlı değildir. Veritabanına `IDepo<T>` ve `IIsBirimi` arayüzleri üzerinden ulaşır; bu arayüzleri `Data` uygular.

## Varlıklar

```mermaid
classDiagram
    class VarlikTemel { <<abstract>> +int Id +Dogrula() }
    class Kisi { <<abstract>> +string AdSoyad +RolAdi* }
    class Kurs { <<abstract>> +Kontenjan* +ToplamUcretHesapla()* }
    class Kayit { +Olustur()$ +GecikenBorc(tarih) +Dondur() +IptalEt() }
    VarlikTemel <|-- Kisi
    VarlikTemel <|-- Kurs
    VarlikTemel <|-- Kayit
    VarlikTemel <|-- Ders
    VarlikTemel <|-- Odeme
    Kisi <|-- Ogrenci
    Kisi <|-- Egitmen
    Kurs <|-- BireyselKurs
    Kurs <|-- GrupKursu
    Ogrenci "1" --> "*" Kayit
    Kurs "1" --> "*" Kayit
    Kayit "1" --> "*" Odeme
    Kurs "1" --> "*" Ders
```

## Yapay zeka servisleri

```mermaid
classDiagram
    class ISohbetServisi { <<interface>> +YanitAlAsync() }
    class HttpSohbetServisi { <<abstract>> #IstekHazirla()* #YanitiCoz()* }
    ISohbetServisi <|.. HttpSohbetServisi
    HttpSohbetServisi <|-- GeminiSohbetServisi
    HttpSohbetServisi <|-- OllamaSohbetServisi
    AsistanServisi --> ISohbetServisi
```

## Hangi kavram nerede

| Kavram | Yer |
| --- | --- |
| Soyut sınıf ve kalıtım | `VarlikTemel` → `Kisi` → `Ogrenci`, `Egitmen`; `KursRaporu` → `ListeRaporu`, `OdemeMakbuzu` |
| Çok biçimlilik | `Kurs.ToplamUcretHesapla()` ve `Kontenjan`; `BireyselKurs` ile `GrupKursu` farklı hesaplar |
| Kapsülleme | `Kayit`: ücret ve durum `private set`, yalnızca `Dondur()`, `IptalEt()` gibi metotlarla değişir |
| Arayüz | `IDepo<T>`, `IIsBirimi`, `IIndirimKurali`, `ISohbetServisi`, `IDuzenlenebilirModul` |
| Generic yapı | `Depo<T>`, `ServisTemel<T>`, `ListeModulu<TSatir>` |
| Koleksiyon | `Dictionary` ile modül ve depo önbelleği, `HashSet` ile öğrenci çakışma kontrolü |
| İstisna yönetimi | `MuzikKursuIstisnasi` ailesi; ekranda `Arayuz.Dene` içinde yakalanır |
| Template method | `ServisTemel<T>.Kaydet`, `HttpSohbetServisi.YanitAlAsync`, `DuzenlemeFormu` |
