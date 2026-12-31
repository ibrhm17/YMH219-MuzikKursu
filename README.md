# YMH219 – Müzik Kursu Otomasyonu

Nesne Tabanlı Programlama dersi dönem projesi. Bir müzik kursunun öğrenci, eğitmen, kurs, ders programı, yoklama ve ödeme işlerini tek programda toplar. Yapay zeka asistanı kurslarla ilgili soruları yanıtlar, öğrenciye kurs önerir ve veliye okunacak gelişim özeti yazar.

**İbrahim Yıldırım** · 250541040 · [ibrhm17](https://github.com/ibrhm17)

![Özet panel](docs/ekranlar/panel.png)

## Özellikler

- **Öğrenci ve eğitmen kaydı:** 18 yaşından küçüklerde veli bilgisi zorunludur. Eğitmenin aylık hakedişi yapılan derslerden hesaplanır.
- **Kursa kayıt:** Kontenjan denetlenir. İkinci kurs (%15) ve çocuk (%10) indirimlerinden yüksek olanı kendiliğinden uygulanır.
- **Ders programı:** Haftalık takvimde aynı saatte derslik, eğitmen veya öğrenci çakışması engellenir. Dersler haftalık tekrarla planlanabilir.
- **Yoklama:** Öğrenci başına katılım ve gelişim notu tutulur.
- **Ödemeler:** Taksit önerilir, borçtan fazla ödeme alınmaz, geciken taksitler listelenir.
- **Çıktılar:** Her liste PDF veya Excel olarak kaydedilir. Ödemeler için PDF makbuz üretilir.
- **Yapay zeka asistanı:** Google Gemini (internet) veya Ollama (yerel) ile çalışır. Öğrenci adı ve iletişim bilgileri modele gönderilmez.
- **Giriş ve yetki:** Yönetici ve sekreter rolleri vardır. Parolalar tuzlanıp özetlenerek saklanır.

## Teknolojiler

| Teknoloji | Kullanım |
| --- | --- |
| C#, .NET 10, Windows Forms | Uygulama |
| DevExpress WinForms 26.2 | Ribbon, Accordion, GridControl, SchedulerControl, ChartControl, LayoutControl, XtraReport |
| SQLite, Entity Framework Core 10 | Veritabanı ve veri erişimi |
| Gemini API, Ollama | Yapay zeka asistanı (`HttpClient`) |
| xUnit, GitHub Actions | 28 test; her gönderimde Windows'ta derleme |

## Kurulum ve çalıştırma

Gereksinimler: Windows, Visual Studio 2026 (**.NET masaüstü geliştirme** iş yükü) ve .NET 10 SDK.

1. [devexpress.com/products/try](https://www.devexpress.com/products/try) adresinde ücretsiz hesap açın. Download Manager sayfasından lisans anahtarı dosyasını (`DevExpress_License.txt`) indirip `%AppData%\DevExpress` klasörüne koyun. Unified Installer kullanıyorsanız anahtarı o yerleştirir.
2. Depoyu klonlayın:
   ```powershell
   git clone https://github.com/ibrhm17/YMH219-MuzikKursu.git
   ```
3. `MuzikKursu.sln` dosyasını açın, **MuzikKursu.WinForms** projesini başlangıç projesi yapın ve **F5**'e basın. DevExpress ve diğer paketler NuGet'ten kendiliğinden iner.
4. İlk açılışta yönetici hesabınızı oluşturun. "Örnek veri ekle" seçiliyse program hayali öğrenci ve derslerle dolu açılır.

Terminalden çalıştırmak için:

```powershell
dotnet run --project src/MuzikKursu.WinForms
dotnet test
```

### Yapay zeka ayarı

**Yapay zeka asistanı → Asistan ayarları** ekranından birini seçin:

- **Gemini:** [aistudio.google.com](https://aistudio.google.com) adresinden API anahtarı alıp girin. Anahtar Windows hesabınıza bağlı olarak şifrelenir ve repoya girmez.
- **Ollama:** [ollama.com](https://ollama.com) adresinden kurup `ollama pull gemma3:4b` komutunu çalıştırın.

Veritabanı ve ayarlar `%LocalAppData%\MuzikKursu` klasöründe durur. Her şeyi sıfırlamak için bu klasörü silin.

### Kurulum dosyası (setup.exe)

[Inno Setup](https://jrsoftware.org/isinfo.php) kuruluyken:

```powershell
dotnet publish src/MuzikKursu.WinForms -c Release -r win-x64 --self-contained -o yayin
iscc kurulum/MuzikKursu.iss
```

DevExpress deneme lisansı yeniden dağıtıma izin vermez; bu yüzden kurulum dosyası repoda paylaşılmaz.

## Proje yapısı

```text
src/MuzikKursu.Core       Varlıklar, iş kuralları, indirimler, yapay zeka servisleri
src/MuzikKursu.Data       EF Core bağlamı, generic depo, örnek veri
src/MuzikKursu.WinForms   DevExpress ekranları, formlar ve PDF raporları
tests/MuzikKursu.Tests    Gerçek SQLite dosyası üzerinde çalışan testler
```

- [Sınıf yapısı ve kullanılan OOP kavramları](docs/mimari.md)
- [Veritabanı tasarımı ve ER şeması](docs/veritabani.md)
- [Proje raporu (PDF)](docs/rapor/Muzik_Kursu_Otomasyonu_Rapor.pdf) ve [Word sürümü](docs/rapor/Muzik_Kursu_Otomasyonu_Rapor.docx)

## Ekranlar

| | |
| --- | --- |
| ![Ders programı](docs/ekranlar/dersprogrami.png) Ders programı | ![Öğrenciler](docs/ekranlar/ogrenci.png) Öğrenciler |
| ![Kurs kayıtları](docs/ekranlar/kayit.png) Kurs kayıtları | ![Geciken taksitler](docs/ekranlar/geciken.png) Geciken taksitler |
| ![Yapay zeka asistanı](docs/ekranlar/asistan.png) Yapay zeka asistanı | ![Yoklama](docs/ekranlar/form-yoklama.png) Yoklama |

Görüntülerdeki bütün kişiler ve telefonlar hayalidir. Görüntüler `MuzikKursu.exe --ekran-goruntusu klasor` komutuyla yeniden üretilebilir.

## Yapay zeka araçlarının kullanımı

Bu projenin kodu, testleri ve belgeleri Claude (Anthropic) yardımıyla hazırlanmıştır.
