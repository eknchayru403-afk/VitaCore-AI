# Test ve canlı demo planı
Önce uygulamayı kapat ve %LOCALAPPDATA%\VitaCoreAI klasörünü yedekle. Gerçek sağlık verileri yerine test profilleri kullan. Visual Studio 2026 ile NuGet restore ve Ctrl+Shift+B. Masaüstünü startup yap. Aşağıdaki senaryoların hiçbirini bu dosyada Windows üzerinde geçmiş gibi işaretlemiyoruz.

| Test | Beklenen |
|---|---|
| Giriş listesi 2 kullanıcı içeriyor | Profil seçiniz; elle seçim yapılmadan giriş yok |
| Eski profili seç | Aktivite/egzersiz tamamlanmadan ana panel açılmaz |
| Yeni yetişkin profili, aktivite boş | Uyarı, ileri geçmez |
| Aynı sentetik boy, yaş ve ağırlıkla iki farklı aktivite | Enerji tahminleri farklı; profil değişikliği saklanır |
| 24 g siyah zeytin | Yaklaşık 0.4 g lif; bilinmiyor ibaresi yok |
| Kaynaksız tarif | Lif bilinmiyor, toplam alt sınır |
| Katalog: yeni test besini ekle, bul, güncelle, sil | CRUD çalışır; yanlış giriş uyarılır |
| Öğün ekle, menü veya çift tık ile gramı değiştir, sil | Günlük hesaplar yeniden hesaplanır |
| Kullanılan besini sil | İlişki kısıtı uyarısı |
| Uygulamayı kapat ve aç | Profiller ve kayıtlar korunur |
| Profil değiştir | Diğer kişinin kayıtları görünmez |
| Excel raporu al | Seçilen tarih tablosu açılır |
| Gemini anahtarı yok | Kullanıcıya uyarı; geçerli anahtarla metin ve görüntü analizi testi |
| AI yanlış sonuç / iptal | Kayıt yapılmaz; geçerli sonuç onaylanır |
| Web demo (opsiyonel) | Localhost, profil seçimi, günlük hareket ve egzersiz; desktop ile ayrı DB |

Bağımsız C# çekirdek testleri: `dotnet run --project tests/VitaCoreAI.CoreTests`. Windows/DevExpress derlemesi ile karıştırılmamalıdır.

## 5–7 dk demo
1. Problem ve amacı 30 saniyede anlat.
2. Profil seçimi veya yeni profil, hareket verisi.
3. Katalog CRUD, öğün ekle/düzenle ve lif ilerlemesi.
4. Su/aktivite kaydı, tarih filtresi, Excel.
5. Gemini metin veya kamera demo (internet ve anahtar hazır).
6. ER, UML, Repository ve interface açıklaması; GitHub'ta gerçek commit geçmişini göster.
