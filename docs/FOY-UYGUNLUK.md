# VitaCore AI — Dönem projesi uygunluk analizi
Kaynak: Nesne Tabanlı Programlama 2. sınıf Dönem Projesi Yönergesi (4 sayfa).

| Föy | Kanıt / dosya | Durum ve kalan işlem |
|---|---|---|
| 2.1 C#, Visual Studio 2026, WinForms | VitaCoreAI.csproj, VitaCoreAI.sln | Kaynakta mevcut; Windows derleme testi gerekli |
| 2.2 DevExpress | XtraForm, GridControl, LookUpEdit, ProgressBarControl, NavigationFrame, AccordionControl, Excel export | Kaynakta mevcut; lisans/deneme ve çözünürlük kontrolü |
| 2.3 Access hariç DB | SQLite, EF Core, AppDbContext, VeritabaniKonumu, VeritabaniGuncelleyici | Uygun; mevcut DB yedeği ve göç testi gerekli |
| 2.4 GitHub | README, .gitignore, orijinal repo | Repo erişimi ve geçmişi bu pakette doğrulanmadı; anlamlı gerçek commitleri kendi repoda tut |
| 2.5 AI | IYapayZekaServisi, GeminiYapayZekaServisi, FormKameraAnaliz, FormAiAsistan | Metin/görüntü analizi, tarif asistanı mevcut; gerçek anahtarla test gerekli |
| 3 OOP | Aşağıdaki sınıf haritası ve servisler | Sınıflar, nesneler, kalıtım, kapsülleme, interface, generic, koleksiyon, try/catch ve katmanlar mevcut |
| 4 Konu seçimi | Beslenme ve yaşam günlüğü | Teknik olarak kapsamlı; sınıftaki en fazla 3 kişi kuralını öğrenci/hoca doğrulamalı |
| 5 CRUD | FormBesinler, Repository<T>, Form1 | Besin ve öğün için CRUD kaynakta mevcut; yeni öğün düzenleme menüsü, onaylı silme, doğrulama |
| 5 İlişkiler | Kullanici 1-N OgunKaydi, Besin 1-N OgunKaydi, Kullanici 1-N AktiviteVeSuKaydi | SQLite EF eşlemeleri mevcut |
| 5 Raporlama | GridControl.ExportToXlsx, GridView.ExportToCsv | Opsiyonel özellik mevcut |
| 6.1 Kaynak + README + commit | ZIP + README | GitHub'a kendi repo geçmişini koruyarak aktar; tek seferlik sahte commit geçmişi oluşturma |
| 6.2 Rapor | RAPOR-TASLAGI.md | Okul numarası, repo bağlantısı ve gerçek güncel ekran görüntüleri eklenmeli |
| 6.3 Demo | TEST-VE-DEMO.md | Gerçek çalıştırma ve canlı teknik anlatım gerekli |
| 7 Rubrik | 25 işlev, 20 OOP, 15 DB, 10 DevExpress, 10 GitHub, 10 rapor, 10 sunum; AI +10 | Kod incelemesi puan garantisi değildir; gerçek demo ve teslim koşulları değerlendirilecek |
| 8 Akademik dürüstlük | Rapor taslağı AI destek beyanı | Öğrenci kodu anlamalı, kendi doğrulamalarını ve süreçteki katkılarını belirtmeli |
| 9 Kaynaklar | README ve VERI-KAYNAKLARI.md | Kaynaklar, kurulum ve veri sınırları dokümante edildi |

AI, bölüm 5'te opsiyonel yazılsa da 2.5 ve rubrik zorunlu diye belirttiğinden korunmuştur. Web ve native mobil zorunlu değil. Web yalnızca localhost demo; farklı SQLite DB, kimlik doğrulama ve senkronizasyon yok. Native mobil yoktur.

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
