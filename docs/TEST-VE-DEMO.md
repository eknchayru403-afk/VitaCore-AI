# Test ve canlı demo planı

Doğrulanan uygulama teslim sürümü: 22.12.2026, e190efc; Windows’ta üç proje başarılı, 0 hata, 1 DevExpress DX1000 değerlendirme uyarısı, 35 çekirdek kontrolü OK. 19 commit, main ve origin/main eşleşti. PDF oluşturma, açma ve sütun kontrolü tamamlandı. Web enerji referansı kullanıcı tarafından doğrulandı. Pirinç lif verisi katalogda ve yeni masaüstü öğününde görüldü; eski öğün kaydı değişmedi. Aşağıdaki liste tekrar sunum provası ve henüz doğrulanmamış uçtan uca senaryolar içindir.

## Teslim öncesi

1. Masaüstü ve API'yi kapatın. %LOCALAPPDATA%\VitaCoreAI klasörünü ve varsa yerel web SQLite veritabanını yedekleyin. Gerçek kişisel veriler yerine örnek profiller kullanın.
2. Proje kökünde `git status --short` ile beklenmedik değişiklik olmadığını kontrol edin. Sunum provasında gerekirse:
   - `dotnet build .\VitaCoreAI\VitaCoreAI.sln`
   - `dotnet run --project .\tests\VitaCoreAI.CoreTests`
   - `dotnet run --project .\VitaCoreAI\VitaCoreAI.csproj`
3. DevExpress lisans uyarısını not edin; gizlemeyin. Daha önce doğrulanan PDF dosyasını ve gerçek ekran görüntüsünü yedek demo olarak hazır tutun.
4. GitHub deposu 22.12.2026 tarihinde herkese açık olarak doğrulandı. README ve docs görüntülenebilmeli, kaynak kodun gerçek commit geçmişi korunmalıdır. Anahtarları, kişisel veritabanı dosyalarını ve parolaları göndermeyin.

## Kontrol senaryoları

| Test | Beklenen |
|---|---|
| Giriş ve yeni kurgusal yetişkin profil | Açık seçim; zorunlu alanlar eksikse uyarı |
| İki profil ve seçili tarih | Kayıtlar birbirine karışmaz |
| Uygulamayı kapat/aç | Profiller ve veriler korunur |
| Katalog CRUD | Örnek besini ekle, listele, güncelle, sil |
| Kullanılan besini sil | İlişki kısıtı uyarısı |
| Öğün ekle, düzenle, sil | Kayıt anı değerleri korunur; tablo ve özet değişir |
| Lif değeri bilinmiyor | Sıfır sayılmaz; yeni referans eklenince yeni masaüstü öğününde görünür, eski snapshot değişmez |
| Su, adım, egzersiz | Tür, tempo, süre ve miktar doğru görünür |
| Excel / CSV | İstenen veriler dosyada açılır |
| PDF — seçili gün | Uygulama menüsünden PDF oluştur; tarayıcıda aç; 10 görünür sütun ve öğünleri kontrol et; Id sütunu görünmez |
| PDF — farklı gün / profil | Dosya adı seçilen güne ait; öğün tablosu aktif profil ve tarihle eşleşir |
| PDF — iptal | İptal edildiğinde dosya oluşturulmaz |
| PDF — yazma/üretim hatası | Kullanıcıya hata; başarı mesajı gösterilmez |
| AI metin analizi | Tahmini sonuçlar önizlenir, onayla veya iptal et |
| AI fotoğraf analizi | Örnek yemek fotoğrafını seç; sonuçları incele |
| AI tarif | Örnek malzemelerden tarif metni görüntülenir |
| Web demo | Yerel profil, katalog, kayıt, tahmini bakım enerjisi referansı ve AI; masaüstünden ayrı DB |

**Önemli:** PDF üretimini kontrol ederken önceden oluşturulmuş eski PDF yerine yeni dosyanın tarihini, boyutunu ve açılışını kontrol edin. Sütunların okunabildiğini doğrulayın. Windows çalıştırması, çekirdek testlerden ayrıdır. DevExpress değerlendirme uyarısı dışa aktarılan belgeye yansıyabilir.

## 5 dakika canlı demo

1. (25 sn) Problem ve uygulamanın amacı.
2. (30 sn) Örnek profil, ana ekran ve tarih filtresi.
3. (50 sn) Katalog CRUD, öğün ekleme ve gramaj düzenleme.
4. (25 sn) Su, adım ve hareket türü/tempo/süre.
5. (60 sn) Gemini metin analizi ve kullanıcı onayı; görsel analiz için gerçek web kanıtı. Ağ/API aksarsa önceki gerçek ekran görüntüsünü göster ve sorunu belirt.
6. (20 sn) Doğrulanmış PDF/Excel çıktısı.
7. (60 sn) ER ilişkileri, TemelVarlik, IRepository<T>, IHesaplanabilir, IYapayZekaServisi; katman ayrımı.
8. (30 sn) Ek web paneli, 35 test, GitHub geçmişi ve sonuç.

Ek süre varsa fotoğraf analizi, tarif asistanı, yeniden başlatma ile kalıcılık ve kod örneklerini canlı gösterin. Web paneli ek özelliktir; ana teslim WinForms uygulamasıdır.

## Teknik soru-cevap için kaynak kod

- `Entities/TemelVarlik.cs`, `Entities/Kullanici.cs`: soyut sınıf ve kapsülleme.
- `Entities/IHesaplanabilir.cs`, `Entities/OgunKaydi.cs`, `Entities/AktiviteVeSuKaydi.cs`: farklı hesaplama davranışları.
- `Data/IRepository.cs`, `Data/Repository.cs`, `Data/AppDbContext.cs`: generic CRUD, ilişkiler, SQLite.
- `Services/IYapayZekaServisi.cs`, `Services/GeminiYapayZekaServisi.cs`: sözleşme, HTTP isteği ve AI yanıt doğrulama.
- `Form1.cs`: seçili profil/tarih, kullanıcı onayı, dışa aktarım.
- `VitaCoreAI.API/Services/AiOnizlemeDeposu.cs`: profil/tarih ile bağlı tek kullanımlık AI onayı.
