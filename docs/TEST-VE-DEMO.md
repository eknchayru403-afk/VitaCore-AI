# Test ve canlı demo planı

Önceki doğrulama: 22.12.2026, ccb46bb; Windows'ta çözüm derlemesi başarılı (DevExpress DX1000 değerlendirme uyarısı), 31 çekirdek kontrol OK. Son PDF güncellemesi de derlendi, 31 test geçti ve örnek PDF çıktısı doğrulandı. Diğer senaryolar aşağıdaki kontrol planında yer almaktadır.

## Teslim öncesi

1. Masaüstü ve API'yi kapatın. %LOCALAPPDATA%\VitaCoreAI klasörünü ve varsa yerel web SQLite veritabanını yedekleyin. Gerçek kişisel veriler yerine örnek profiller kullanın.
2. Proje kökünde `git status --short` ile beklenmedik değişiklik olmadığını kontrol edin. PDF güncellemesi sonrasında:
   - `dotnet build .\VitaCoreAI\VitaCoreAI.sln`
   - `dotnet run --project .\tests\VitaCoreAI.CoreTests`
   - `dotnet run --project .\VitaCoreAI\VitaCoreAI.csproj`
3. DevExpress lisans uyarısını not edin; gizlemeyin. PDF çıktı kontrolü başarılıysa ekran görüntüsünü alın ve rapora ekleyin.
4. GitHub deposunda hocanın erişimi olmalıdır. README ve docs görüntülenebilmeli, kaynak kodun gerçek commit geçmişi korunmalıdır. Anahtarları, kişisel veritabanı dosyalarını ve parolaları göndermeyin.

## Kontrol senaryoları

| Test | Beklenen |
|---|---|
| Giriş ve yeni kurgusal yetişkin profil | Açık seçim; zorunlu alanlar eksikse uyarı |
| İki profil ve seçili tarih | Kayıtlar birbirine karışmaz |
| Uygulamayı kapat/aç | Profiller ve veriler korunur |
| Katalog CRUD | Örnek besini ekle, listele, güncelle, sil |
| Kullanılan besini sil | İlişki kısıtı uyarısı |
| Öğün ekle, düzenle, sil | Kayıt anı değerleri korunur; tablo ve özet değişir |
| Lif değeri bilinmiyor | Sıfır sayılmaz |
| Su, adım, egzersiz | Tür, tempo, süre ve miktar doğru görünür |
| Excel / CSV | İstenen veriler dosyada açılır |
| PDF — seçili gün | Uygulama menüsünden PDF oluştur; tarayıcıda aç; 10 görünür sütun ve öğünleri kontrol et; Id sütunu görünmez |
| PDF — farklı gün / profil | Dosya adı seçilen güne ait; öğün tablosu aktif profil ve tarihle eşleşir |
| PDF — iptal | İptal edildiğinde dosya oluşturulmaz |
| PDF — yazma/üretim hatası | Kullanıcıya hata; başarı mesajı gösterilmez |
| AI metin analizi | Tahmini sonuçlar önizlenir, onayla veya iptal et |
| AI fotoğraf analizi | Örnek yemek fotoğrafını seç; sonuçları incele |
| AI tarif | Örnek malzemelerden tarif metni görüntülenir |
| Web demo | Yerel profil, katalog, kayıt ve AI; masaüstünden ayrı DB |

**Önemli:** PDF üretimini kontrol ederken önceden oluşturulmuş eski PDF yerine yeni dosyanın tarihini, boyutunu ve açılışını kontrol edin. Sütunların okunabildiğini doğrulayın. Windows çalıştırması, çekirdek testlerden ayrıdır. DevExpress değerlendirme uyarısı dışa aktarılan belgeye yansıyabilir.

## 5–7 dakika canlı demo

1. (30 sn) Problem: öğün, su ve hareket kayıtlarının tek bir yerel uygulamada tutulması.
2. (45 sn) Kurgusal profil seçimi, tarih filtresi ve ana ekran. 
3. (60 sn) Katalog CRUD; örnek öğün kaydı ekleme ve gramaj düzenleme.
4. (45 sn) Hareket/adım/su kayıtları ve geçmişi; yaklaşık brüt enerji tahmininin ölçüm olmadığını söyle.
5. (60 sn) Masaüstünde metinle AI analizi, onay; varsa görsel analiz. İnternet sorunu olursa önceki gerçek ekran görüntülerini göster ve bağlantı hatasını dürüstçe açıkla.
6. (30 sn) PDF veya Excel dışa aktarımını göster; PDF yalnızca doğrulanırsa sun.
7. (60 sn) ER şeması ve OOP: TemelVarlik, IRepository<T>, IHesaplanabilir, IYapayZekaServisi, katmanlar.
8. (30 sn) Ek web paneli, GitHub commit geçmişi ve veri sınırları.

## Teknik soru-cevap için kaynak kod

- `Entities/TemelVarlik.cs`, `Entities/Kullanici.cs`: soyut sınıf ve kapsülleme.
- `Entities/IHesaplanabilir.cs`, `Entities/OgunKaydi.cs`, `Entities/AktiviteVeSuKaydi.cs`: farklı hesaplama davranışları.
- `Data/IRepository.cs`, `Data/Repository.cs`, `Data/AppDbContext.cs`: generic CRUD, ilişkiler, SQLite.
- `Services/IYapayZekaServisi.cs`, `Services/GeminiYapayZekaServisi.cs`: sözleşme, HTTP isteği ve AI yanıt doğrulama.
- `Form1.cs`: seçili profil/tarih, kullanıcı onayı, dışa aktarım.
- `VitaCoreAI.API/Services/AiOnizlemeDeposu.cs`: profil/tarih ile bağlı tek kullanımlık AI onayı.

