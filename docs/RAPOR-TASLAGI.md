# Fırat Üniversitesi — Nesne Tabanlı Programlama
## VitaCore AI | Bireysel dönem projesi
Ad Soyad: Hayrunnisa Ekinci  
Öğrenci numarası: [öğrenci dolduracak]  
GitHub: [gerçek repo bağlantısı]

## 1. Özet ve amaç
Uygulama birden fazla yerel kullanıcı profilinin öğün, su ve hareket kayıtlarını saklamasını; seçilen tarihte makro ve lif tüketimini incelemesini; katalog yönetimini ve Gemini ile doğal dil/görüntüden besin ayrıştırmayı amaçlar. Sağlık verileri ve enerji değerleri eğitim amaçlı tahminlerdir; klinik diyet reçetesi değildir.

## 2. Teknolojiler
C#, Visual Studio 2026, .NET 8 Windows Forms, DevExpress, SQLite ve Entity Framework Core, HttpClient ve Google Gemini, OpenCvSharp, GitHub. İkincil .NET 10 ASP.NET Core API ve mobil uyumlu yerel web demo.

## 3. Veritabanı
Kullanicilar, Besinler, OgunKayitlari, AktiviteVeSuKayitlari tabloları birincil anahtar Id kullanır. Öğün tablosu kullanıcı ve besin yabancı anahtarlarına sahiptir; aktivite tablosu kullanıcıya bağlanır. Katalogda lif kolonunun null olması eksik veri anlamına gelir. Yeni hareket ve egzersiz bilgileri geriye uyumlu nullable kolonlar ile eklendi. Veritabanı Windows kullanıcı klasöründe kalıcıdır. ER şeması FOY-UYGUNLUK.md dosyasında.

## 4. Mimari ve OOP
Forms UI; Services hesaplama ve AI; Data DbContext ve Repository; Entities alan modeli. TemelVarlik, ortak kimlik ve tarih bilgisi için kalıtım sağlar. IHesaplanabilir, öğün ve aktivite nesnelerine ortak işlem sözleşmesi sağlar. IYapayZekaServisi, Gemini bağımlılığının soyutlanmasını sağlar. Repository<T> generic CRUD yapar. Kullanici boy/kilo property'lerinde kontrol yapar. List/Dictionary koleksiyonları katalog ve hedef kartlarını temsil eder. UML sınıf ilişkileri FOY-UYGUNLUK.md dosyasındadır.

## 5. Arayüz ve kullanım
- Profil seçimi: hiçbir kayıt otomatik seçilmez. [güncel ekran görüntüsü]
- Yeni profil: günlük hareket ve egzersiz sıklığı zorunlu. [güncel ekran görüntüsü]
- Ana panel: günlük öğün tablosu, makro/lif/su göstergeleri. [güncel ekran görüntüsü]
- Katalog: ekle, filtrele, güncelle, sil ve CSV. [güncel ekran görüntüsü]
- Öğün: ekle, düzenle, sil; Excel dışa aktarma. [güncel ekran görüntüsü]
- Gemini: metin ve kamera ile tahmini besin ayrıştırma; AI sonuç onayı. [güncel ekran görüntüsü]

## 6. Karşılaşılan sorunlar ve çözümler
Başta veritabanı çalışma klasöründe kaldığından yeni sürümde profil görünmüyordu. Kalıcı LocalAppData konumuna geçildi. Profil seçiminin otomatik gelmesi kaldırıldı. Lif bilgisi olmayan kayıtlar 0 gösterilmiyor; kaynakla eşleşenler tamamlanıyor. Sabit aktivite varsayımı yerine iki profil alanı ve tahmini hesaplama eklendi. Öğün düzenleme, AI giriş kontrolü ve işlemsel kayıt geliştirildi.

## 7. Sonuç ve sınırlar
Mevcut masaüstü kaynak kodu föydeki teknik yapıya uygun hazırlanmıştır. Derleme, DevExpress deneme/lisans durumu, API sağlayıcı yanıtı ve gerçek kayıtlar Windows ortamında doğrulanmalıdır. Canlı demo, GitHub erişimi ve Commit geçmişi ayrı olarak doğrulanır. Web ayrı yerel veritabanı kullanır; güvenli çok kullanıcılı sunucu veya native mobil değildir.

## 8. Kaynaklar ve akademik dürüstlük
VERI-KAYNAKLARI.md; https://learn.microsoft.com/ef/core/ ; https://www.devexpress.com/ ; https://github.com/ ; https://ai.google.dev/
Bu proje geliştirilirken ChatGPT ile hata analizi, kaynak kodu düzenleme, veri kaynaklarının araştırılması, test planı ve rapor taslağı hazırlanmasında yapay zekâ desteği kullanılmıştır. Öğrenci kendi çalıştırma sonuçlarını, ekran görüntülerini, gerçek commitlerini ve katkılarını rapora ekleyecektir.
