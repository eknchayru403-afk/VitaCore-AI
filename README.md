# VitaCore AI

Fırat Üniversitesi · Nesne Tabanlı Programlama dönem projesi  
Geliştiren: Hayrunnisa Ekinci (240541043)

VitaCore AI, C# / DevExpress Windows Forms ile geliştirilen yerel bir beslenme ve yaşam takip uygulamasıdır. SQLite veritabanı, OOP tabanlı veri erişimi ve Gemini API entegrasyonu içerir. Ek olarak ASP.NET Core API üzerinde mobil ekranlara uyumlu yerel web paneli bulunmaktadır.

> Eğitim amaçlı yerel demo: yalnızca kurgusal yetişkin profilleri kullanın. Besin/aktivite sonuçları ve AI çıktıları tahmindir, klinik ölçüm veya kişisel diyet reçetesi değildir. Web panelinde kimlik doğrulaması yoktur; internete açılmamalıdır. Masaüstü ve web kendi veritabanlarını kullanır, senkronizasyon yoktur.

## Özellikler

- Açık profil seçimi, profil oluşturma/güncelleme, tarih bazlı veri ayrımı.
- Besin kataloğunda ekleme, listeleme, filtreleme, güncelleme ve silme (CRUD).
- Öğün kaydı ekleme, düzenleme, silme; kayıt anındaki besin değerleri korunur.
- Makro ve lif özetleri, bilinmeyen lif alanının bilinmeyen olarak gösterilmesi.
- Su kaydı, günlük adım toplamı ve egzersiz türü, tempo, süre bilgisi. Referanslı egzersizlerde yaklaşık brüt enerji; tek başına adım sayısından enerji tahmini yapılmaz.
- Gemini ile metin ve yemek fotoğrafı analizi, kayıt öncesi kullanıcı onayı, malzemelerle tarif önerisi.
- Masaüstünde günlük öğün XLSX dışa aktarımı, katalog CSV dışa aktarımı; PDF öğün raporu oluşturma ve açma işlemleri Windows üzerinde doğrulanmıştır.
- Yerel web panelinde ayrı profil ve besin kayıtları, AI önizlemesi/onayı; internet üzerinden dağıtım veya native mobil uygulama değildir.

## Gereksinimler

- Windows, Visual Studio 2026 ve .NET Desktop Development.
- .NET 8 Windows Desktop hedefi ve .NET 10 SDK (API ve paylaşılan proje).
- DevExpress 26.1.7 paket erişimi (öğrencinin yerel geliştirme/demoda kullandığı değerlendirme sürümü veya uygun lisans).
- Gemini özellikleri için geçerli API anahtarı ve internet bağlantısı.

Deneme sürümünün lisans uyarıları gizlenmez. Yeniden dağıtılabilir setup.exe doğrulanmamıştır; değerlendirmeye özel kütüphanelerin yeniden dağıtımı için lisans koşulları gözetilmelidir.

## Kurulum ve çalıştırma

GitHub'daki kaynak kodu kendi bilgisayarınıza klonlayın veya erişim verilen depoyu açın.
Visual Studio üzerinden `VitaCoreAI/VitaCoreAI.sln` çözümünü açın; NuGet restore ve Build yapın. Masaüstü için `VitaCoreAI` projesini startup project seçin.

Proje kök dizininde PowerShell ile:

```powershell
dotnet build .\VitaCoreAI\VitaCoreAI.sln
dotnet run --project .\tests\VitaCoreAI.CoreTests
dotnet run --project .\VitaCoreAI\VitaCoreAI.csproj
```

Gemini servisi `GEMINI_API_KEY` ortam değişkeninden anahtarı okur; anahtarı koda, README'ye, ekran görüntülerine veya GitHub'a yazmayın. İsteğe bağlı `GEMINI_MODEL` ortam değişkeni sağlayıcı erişimiyle uyumlu model seçmek için kullanılabilir.

Web sürümü için ayrı bir PowerShell penceresinde:

```powershell
dotnet run --project .\VitaCoreAI.API\VitaCoreAI.API.csproj --no-launch-profile --urls http://localhost:5131
```

Tarayıcıda http://localhost:5131 adresini açın. Çalıştırma sırasında ilgili terminal açık kalmalıdır. Her iki uygulama da aynı anda yerel olarak kullanılabilir; kayıtlar otomatik olarak eşitlenmez.

## Mimari

| Proje / katman | Görev |
|---|---|
| `VitaCoreAI` – Forms / Form1 | Windows Forms ve DevExpress arayüzü |
| Entities | Alan nesneleri ve ortak hesaplama sözleşmeleri |
| Data | AppDbContext, Repository ve SQLite erişimi |
| Services | Beslenme hesabı, hareket ve Gemini işlemleri |
| `VitaCoreAI.Shared` | Ortak DTO/model ve hesaplama servisleri |
| `VitaCoreAI.API` | ASP.NET Core yerel API ve web arayüzü |
| `tests/VitaCoreAI.CoreTests` | Deterministik çekirdek doğrulama senaryoları |

OOP örnekleri: `TemelVarlik` soyut temel sınıfı, `Kullanici` özelliklerinde kapsülleme, `IHesaplanabilir` üzerinden farklı uygulamalar, `IRepository<T>` / `Repository<T>` generic veri erişimi ve `IYapayZekaServisi` soyutlaması. Modelde kullanıcı–öğün, besin–öğün ve kullanıcı–aktivite bire-çok ilişkileri vardır.

## Veri saklama ve güvenlik

Masaüstü veritabanı `%LOCALAPPDATA%\VitaCoreAI\vitacore.db` konumundadır. API ayrı bir SQLite veritabanı kullanır. Yeni şema kolonları mevcut kayıtlar korunarak uygulama başlangıcında eklenir. Güncellemeden önce uygulamaları durdurup yerel veritabanı dosyalarını yedekleyin; farklı veritabanları otomatik birleştirilmez. Yerel veritabanları, sırlar ve ortam dosyaları repoya eklenmemelidir.

## Test durumu

22 Aralık 2026 tarihinde öğrenci bilgisayarında `ccb46bb` sürümünün derlenmesi başarılı olmuş; 31 çekirdek kontrolü OK sonucu vermiştir. Masaüstü metin analizi ve kayıt, hareket/adım/su ekranı, XLSX çıktısı; web profil, fotoğraf analizi ve tarif yanıtı kullanıcı tarafından denenmiştir. DevExpress değerlendirme uyarısı bulunmaktadır. Son PDF güncellemesi de başarıyla derlenmiş, 31 çekirdek test geçmiş ve örnek PDF çıktısı doğrulanmıştır. Çekirdek testler canlı Gemini veya tüm WinForms kontrollerini sınamaz.

## Belgeler

- [Föy ve OOP uygunluk haritası](docs/FOY-UYGUNLUK.md)
- [Test ve canlı demo planı](docs/TEST-VE-DEMO.md)
- [Veri kaynakları ve yöntem sınırları](docs/VERI-KAYNAKLARI.md)
- [Rapor bilgileri](docs/RAPOR-TASLAGI.md)

Referanslar: [DevExpress PDF Export](https://docs.devexpress.com/WindowsForms/DevExpress.XtraGrid.GridControl.ExportToPdf(System.IO.Stream)), [EF Core](https://learn.microsoft.com/ef/core/), [Google Gemini API](https://ai.google.dev/).

## Akademik dürüstlük

Projede Gemini uygulama özelliği olarak; ChatGPT kod yardımı, hata analizi, doğrulama planı, veri kaynakları ve rapor düzenleme desteği için kullanılmıştır. Öğrenci kendi bilgisayarında çalıştırma, test, kullanıcı geri bildirimi, Git commit/push ve sunum süreçlerini yürütür.


