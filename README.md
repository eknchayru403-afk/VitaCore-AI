# VitaCore AI
C# / DevExpress Windows Forms beslenme ve yaşam takibi. ASP.NET Core API ve mobil uyumlu web demo eklenmiştir.

## Çalıştırma
- Visual Studio 2026, .NET 8 Windows Desktop ve .NET 10 SDK, lisanslı veya deneme DevExpress 26.1.7 paket erişimi gerekir.
- `VitaCoreAI/VitaCoreAI.sln` açın, NuGet restore yapın, masaüstü projesini başlangıç projesi seçin.
- Gemini için `GEMINI_API_KEY` ortam değişkenini kendi anahtarınızla ayarlayın; repoya koymayın. Model erişimini ayrıca doğrulayın.
- Web demo: `dotnet run --project VitaCoreAI.API --no-launch-profile --urls http://localhost:5080` ve tarayıcıda `http://localhost:5080`.
- Web demo kimlik doğrulaması içermez; yalnızca localhost ve sentetik profil verileriyle kullanın. İnternete açmayın. Masaüstü ve API ayrı SQLite dosyaları kullanır, senkronizasyon henüz yoktur.

## Mimari ve OOP
Entities/Models: TemelVarlik kalıtımı; IRepository<T> ve Repository<T>: generic veri erişimi; IYapayZekaServisi: servis soyutlaması; Forms: arayüz; Services: iş mantığı. Kullanıcı–öğün, besin–öğün, kullanıcı–aktivite ilişkileri.

## Doğrulama listesi
Windows üzerinde derleme; profil oluşturma; besin ekle/listele/güncelle/sil; CSV dışa aktar; öğün/su/aktivite; Gemini metin ve kamera; web demo ve mobil ekran boyutu. Mevcut DB dosyalarını yedekleyin: EnsureCreated şema göçü yapmaz. API ilişkileri için yeni demo DB kullanın.

## Veri ve teslim
API kataloğu mevcut masaüstü besin listesinden genişletildi. Değerler mevcut projeden alınmış yaklaşık değerlerdir, bağımsız doğrulanmadı. Gerçek sağlık verisi kullanmayın. Git geçmişinizi kendi mevcut deponuzda koruyun; bu ZIP .git içermez. Yapay zekâ kod desteğini raporda belirtin. Rapor, gerçek ekran görüntüleri, repo bağlantısı ve canlı demo öğrenci tarafından tamamlanmalıdır.


## Masaüstü profil kalıcılığı
Veritabanı artık `%LOCALAPPDATA%\VitaCoreAI\vitacore.db` konumundadır. İlk açılışta hedef yoksa aynı çalıştırma klasöründeki eski SQLite dosyası backup API ile aktarılır. Başka klasördeki eski kayıtları geri almak için tüm uygulamaları kapatın, eski `bin/Debug/net8.0-windows` klasöründeki veritabanını ve varsa `-wal`, `-shm` dosyalarını birlikte yedekleyin. Hedef veritabanı henüz yoksa eski dosyaları yeni çalıştırma klasörüne yerleştirip uygulamayı başlatın. Hedef zaten varsa üzerine yazmayın; iki veritabanı otomatik birleştirilmez. Windows üzerinde derleme ve yeniden açılış testi gereklidir.

## Son güncelleme
- Girişte profil seçimi boş başlar. Eski kayıtlar hareket/egzersiz bilgisi yoksa bir defa tamamlanır.
- Aktivite düzeyine göre eğitim amaçlı bakım enerjisi tahmini; kilo değiştirme hedefi otomatik kalori kısıtlamasına dönüşmez.
- Referans lif değerleri yalnızca eksik alanlara uygulanır. Bilinmeyen tarifler NULL kalır.
- Seçili öğün düzenleme, doğrulama ve AI metin kaydı için onay; masaüstü AI kayıt işlemi tek transaction.
- `docs/FOY-UYGUNLUK.md`, `docs/RAPOR-TASLAGI.md`, `docs/VERI-KAYNAKLARI.md`, `docs/TEST-VE-DEMO.md` teslim hazırlığı içindir. Rapor gerçek okul numarası, repo URL ve güncel ekran görüntüleri ile tamamlanır.
- Güncellemeden önce Windows uygulamasını kapat ve %LOCALAPPDATA%\VitaCoreAI klasörünü yedekle. Yeni sürümü açtığında kolonlar mevcut kayıtları silmeden eklenir.
