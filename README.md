# VitaCore AI

Fırat Üniversitesi · Nesne Tabanlı Programlama dönem projesi  
Geliştiren: Hayrunnisa Ekinci (240541043)

VitaCore AI, C# / DevExpress Windows Forms ile geliştirilen yerel bir beslenme ve yaşam takip uygulamasıdır. SQLite veritabanı, OOP tabanlı veri erişimi ve Gemini API entegrasyonu içerir. Ek olarak ASP.NET Core API üzerinde mobil ekranlara uyumlu yerel web paneli bulunmaktadır.

> Eğitim amaçlı yerel demo: yalnızca kurgusal yetişkin profilleri kullanın. Besin/aktivite sonuçları ve AI çıktıları tahmindir, klinik ölçüm veya kişisel diyet reçetesi değildir. Web panelinde kimlik doğrulaması yoktur; internete açılmamalıdır. Masaüstü ve web kendi veritabanlarını kullanır, senkronizasyon yoktur.

## Özellikler

- Açık profil seçimi, profil oluşturma/güncelleme, tarih bazlı veri ayrımı.
- Besin kataloğunda ekleme, listeleme, filtreleme, güncelleme ve silme (CRUD).
- Öğün kaydı ekleme, düzenleme, silme; masaüstünde kayıt anındaki besin değerleri korunur.
- Makro ve lif özetleri; bilinmeyen lif sıfır sayılmaz. USDA kaynaklı sade pirinç, haşlanmış fasulye ve sade omlet referansları eklenmiştir.
- Su kaydı, günlük adım toplamı ve egzersiz türü, tempo, süre bilgisi. Referanslı egzersizlerde yaklaşık brüt enerji; tek başına adım sayısından enerji tahmini yapılmaz.
- Gemini ile metin ve yemek fotoğrafı analizi, kayıt öncesi kullanıcı onayı, malzemelerle tarif önerisi.
- Masaüstünde günlük öğün XLSX dışa aktarımı, katalog CSV dışa aktarımı; PDF öğün raporu oluşturma ve açma işlemleri Windows üzerinde doğrulanmıştır.
- Yerel web panelinde ayrı profil ve besin kayıtları, tahmini bakım enerjisi referansı ve AI önizlemesi/onayı; internet üzerinden dağıtım veya native mobil uygulama değildir.

## Gereksinimler

- Windows, Visual Studio 2026 ve .NET Desktop Development.
- .NET 8 Windows Desktop hedefi ve .NET 10 SDK (API ve paylaşılan proje).
- DevExpress 26.1.7 paket erişimi (öğrencinin yerel geliştirme/demoda kullandığı değerlendirme sürümü veya uygun lisans).
- Gemini özellikleri için geçerli API anahtarı ve internet bağlantısı.

Deneme sürümünün lisans uyarıları gizlenmez. Yeniden dağıtılabilir setup.exe doğrulanmamıştır; değerlendirmeye özel kütüphanelerin yeniden dağıtımı için lisans koşulları gözetilmelidir.

## Kurulum ve çalıştırma

GitHub deposu herkese açıktır: [VitaCore-AI](https://github.com/eknchayru403-afk/VitaCore-AI).
Kaynak kodu ilk kez alıyorsanız PowerShell ile:

```powershell
git clone https://github.com/eknchayru403-afk/VitaCore-AI.git
cd VitaCore-AI
```

Mevcut bir klonunuz varsa yeniden klonlamak yerine kendi proje dizininizi açın.
Visual Studio üzerinden `VitaCoreAI/VitaCoreAI.sln` çözümünü açın; NuGet restore ve Build yapın. Masaüstü için `VitaCoreAI` projesini startup project seçin.

Proje kök dizininde PowerShell ile:

```powershell
dotnet build .\VitaCoreAI\VitaCoreAI.sln
dotnet run --project .\tests\VitaCoreAI.CoreTests
dotnet run --project .\VitaCoreAI\VitaCoreAI.csproj
```

Gemini servisi `GEMINI_API_KEY` ortam değişkeninden anahtarı okur; anahtarı koda, README'ye, ekran görüntülerine veya GitHub'a yazmayın. Web API için isteğe bağlı `GEMINI_MODEL` ortam değişkeni kullanılabilir. Masaüstü servisi kendi model listesinden sırayla deneme yapar.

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

Masaüstü veritabanı `%LOCALAPPDATA%\VitaCoreAI\vitacore.db` konumundadır. API ayrı bir SQLite veritabanı kullanır. Yeni şema kolonları mevcut kayıtlar korunarak uygulama başlangıcında eklenir. Güncellemeden önce uygulamaları durdurup yerel veritabanı dosyalarını yedekleyin; farklı veritabanları otomatik birleştirilmez. Masaüstünde öğün snapshot korunur; web öğün hesabı mevcut katalogla ilişkilidir, tam snapshot mekanizması masaüstüne özgüdür. Yerel veritabanları, sırlar ve ortam dosyaları repoya eklenmemelidir.

## Test durumu

22 Aralık 2026 tarihinde son doğrulanan uygulama sürümü [`e190efc`](https://github.com/eknchayru403-afk/VitaCore-AI/commit/e190efc): Windows’ta üç proje başarılı, 0 derleme hatası, 1 DevExpress DX1000 değerlendirme uyarısı, **35 çekirdek kontrol OK, 0 başarısız** (önceki 31 kontrol + 4 yeni lif kontrolü). Masaüstü metin analizi ve kayıt, hareket/adım/su, XLSX ve PDF çıktı; web profil, fotoğraf analizi ve tarif yanıtı öğrenci bilgisayarında doğrulanmıştır. PDF sütun genişlikleri düzeltilmiş ve çıktı yeniden açılarak kontrol edilmiştir. Web enerji kartı (`9d9152b`) ile yeni lif referansları (`e190efc`) kullanıcı tarafından doğrulanmıştır. Masaüstünde yeni pirinç öğünü güncel katalog lifini gösterirken eski öğün kaydı değişmemiştir. Çekirdek testler canlı Gemini veya tüm WinForms kontrollerini sınamaz.

## Geliştirme geçmişi

[Commit geçmişi](https://github.com/eknchayru403-afk/VitaCore-AI/commits/main/) 22 Aralık 2026 tarihli son doğrulanan uygulama sürümü `e190efc` itibarıyla **19 commit** içeriyordu.

| Tarih | Öne çıkan geliştirmeler |
|---|---|
| 12.12.2026 | `0f2f55b` alan modeli, `8672a1e` EF Core ve Repository, `90e8e2f` Gemini, `5321b0a` katalog CRUD, `241b3dd` arayüz |
| 15.12.2026 | `4ce3009` kamera ve görsel analiz |
| 21.12.2026 | `14563bd` Web API, `45c640f` kalıcılık ve profil ayrımı, `d49e257` hesaplama/testler, `f596895` bağımlılık ve nullable düzeltmeleri, `01709f1` web paneli ve hareket |
| 22.12.2026 | `4c82895` AI önizleme/onay, `ccb46bb` masaüstü kayıtları, `4d2a6e5` PDF ve teslim dokümantasyonu, `9d9152b` web enerji referansı, `e190efc` lif kaynakları ve testler |

Uygulamanın son doğrulanan sürümünü gösteren commit ile daha sonra yapılan dokümantasyon değişiklikleri ayrı değerlendirilir.

## Belgeler

- [Föy ve OOP uygunluk haritası](docs/FOY-UYGUNLUK.md)
- [Test ve canlı demo planı](docs/TEST-VE-DEMO.md)
- [Veri kaynakları ve yöntem sınırları](docs/VERI-KAYNAKLARI.md)
- [Rapor bilgileri](docs/RAPOR-TASLAGI.md)

Referanslar: [DevExpress PDF Export](https://docs.devexpress.com/WindowsForms/DevExpress.XtraGrid.GridControl.ExportToPdf(System.IO.Stream)), [EF Core](https://learn.microsoft.com/ef/core/), [Google Gemini API](https://ai.google.dev/).

## Akademik dürüstlük

Projede Gemini uygulama özelliği olarak; ChatGPT kod yardımı, hata analizi, doğrulama planı, veri kaynakları ve rapor düzenleme desteği için kullanılmıştır. Öğrenci kendi bilgisayarında çalıştırma, test, kullanıcı geri bildirimi, Git commit/push ve sunum süreçlerini yürütür.
