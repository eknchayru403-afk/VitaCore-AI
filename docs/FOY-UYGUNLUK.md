# VitaCore AI — Dönem projesi uygunluk analizi
Kaynak: Nesne Tabanlı Programlama 2. sınıf Dönem Projesi Yönergesi (4 sayfa).

| Föy | Kanıt / dosya | Durum ve kalan işlem |
|---|---|---|
| 2.1 C#, Visual Studio 2026, WinForms | VitaCoreAI.csproj, VitaCoreAI.sln | 22.12.2026 son doğrulanan uygulama sürümü e190efc: üç proje başarılı, 0 hata, 1 DX1000 uyarısı |
| 2.2 DevExpress | XtraForm, GridControl, LookUpEdit, ProgressBarControl, NavigationFrame, AccordionControl, Excel export | Arayüz ve Excel çıkışı ekran görüntüleriyle doğrulandı; yerel deneme lisansı uyarısı mevcut |
| 2.3 Access hariç DB | SQLite, EF Core, AppDbContext, VeritabaniKonumu, VeritabaniGuncelleyici | Uygun; kalıcılık ve profil filtreleme kullanıcı tarafından denendi, güncelleme öncesi yedek al |
| 2.4 GitHub | README, .gitignore, orijinal repo | 22.12.2026 tarihli uygulama sürümü e190efc; 19 commit ve push doğrulandı. GitHub deposu giriş yapılmadan açılabiliyor |
| 2.5 AI | IYapayZekaServisi, GeminiYapayZekaServisi, FormKameraAnaliz, FormAiAsistan | Masaüstü metin analizi ve onay; web fotoğraf/tarif sonuçları gerçek demo görüntüleriyle gösterildi |
| 3 OOP | Aşağıdaki sınıf haritası ve servisler | Sınıflar, nesneler, kalıtım, kapsülleme, interface, generic, koleksiyon, try/catch ve katmanlar mevcut |
| 4 Konu seçimi | Beslenme ve yaşam günlüğü | Teknik olarak kapsamlı; sınıftaki en fazla 3 kişi kuralını öğrenci/hoca doğrulamalı |
| 5 CRUD | FormBesinler, Repository<T>, Form1 | Besin ve öğün için CRUD kaynakta mevcut; yeni öğün düzenleme menüsü, onaylı silme, doğrulama |
| 5 İlişkiler | Kullanici 1-N OgunKaydi, Besin 1-N OgunKaydi, Kullanici 1-N AktiviteVeSuKaydi | SQLite EF eşlemeleri mevcut |
| 5 Raporlama | GridControl.ExportToXlsx, GridView.ExportToCsv, GridControl.ExportToPdf(Stream) | XLSX/CSV mevcut; PDF oluşturma ve açma işlemleri Windows üzerinde doğrulandı |
| 6.1 Kaynak + README + commit | GitHub + README | Son doğrulanan uygulama sürümü e190efc itibarıyla 19 anlamlı commit; README, kaynak kod ve belgeler mevcut |
| 6.2 Rapor | 26 sayfalık Word/PDF proje raporu | Kapak (240541043), UML, ER, Gantt, ekran görüntüleri, kaynaklar ve AI katkısı mevcut; PDF uygulama çıktısının ekran görüntüsü eklendi; beş UML ve ER mevcut |
| 6.3 Demo | TEST-VE-DEMO.md | Son doğrulanan uygulama sürümünde Windows derleme ve 35 test OK; web enerji referansı ve yeni masaüstü lif kaydı doğrulandı; canlı sunum provası yapılmalı |
| 7 Rubrik | 25 işlev, 20 OOP, 15 DB, 10 DevExpress, 10 GitHub, 10 rapor, 10 sunum; AI +10 | Kod incelemesi puan garantisi değildir; gerçek demo ve teslim koşulları değerlendirilecek |
| 8 Akademik dürüstlük | Güncel rapor ve README AI destek beyanı | Öğrenci kodu anlamalı, kendi doğrulamalarını ve süreçteki katkılarını belirtmeli |
| 9 Kaynaklar | README ve VERI-KAYNAKLARI.md | Kaynaklar, kurulum ve veri sınırları dokümante edildi |

AI, bölüm 5'te opsiyonel yazılsa da 2.5 ve rubrik zorunlu diye belirttiğinden korunmuştur. Web ve native mobil zorunlu değil. Web yalnızca localhost demo; farklı SQLite DB, kimlik doğrulama ve senkronizasyon yok. Öğün snapshot desteği masaüstüne özgüdür. Native mobil yoktur.

İlk resmî föyde raporlama opsiyoneldir ve setup.exe şartı yoktur. Sonradan paylaşılan örnek NTP raporunda uygulama PDF çıktısı ve setup.exe yer alır. PDF çıktısı Windows üzerinde oluşturulmuş ve açılarak doğrulanmıştır. Setup.exe doğrulanmış bir çıktı değildir; DevExpress deneme sürümünün yeniden dağıtım koşulları ayrıca dikkate alınmalıdır.

## ER şeması
```mermaid
erDiagram
    KULLANICILAR ||--o{ OGUNKAYITLARI : kaydeder
    BESINLER ||--o{ OGUNKAYITLARI : icerir
    KULLANICILAR ||--o{ AKTIVITEVESUKAYITLARI : kaydeder
    KULLANICILAR {
      int Id PK
      string AdSoyad
      int Yas
      int GunlukHareket "nullable eski kayıt"
      int EgzersizSikligi "nullable eski kayıt"
    }
    BESINLER {
      int Id PK
      string Ad
      double Kalori100g
      double Lif100g "nullable"
    }
    OGUNKAYITLARI {
      int Id PK
      int KullaniciId FK
      int BesinId FK
      double Gramaj
      datetime Tarih
      double ToplamKalori
    }
    AKTIVITEVESUKAYITLARI {
      int Id PK
      int KullaniciId FK
      datetime Tarih
      int SureDakika
      double IcilenSuMl
    }
```
## UML (özet)
```mermaid
classDiagram
    TemelVarlik <|-- Kullanici
    TemelVarlik <|-- Besin
    TemelVarlik <|-- OgunKaydi
    TemelVarlik <|-- AktiviteVeSuKaydi
    IHesaplanabilir <|.. OgunKaydi
    IHesaplanabilir <|.. AktiviteVeSuKaydi
    IRepository <|.. Repository
    IYapayZekaServisi <|.. GeminiYapayZekaServisi
    Form1 --> BeslenmeAnalizServisi
    Form1 --> IYapayZekaServisi
    Repository --> AppDbContext
    BeslenmeAnalizServisi --> AktiviteProfili
    AppDbContext --> SQLite
```
