using VitaCoreAI.API.Services;
using VitaCoreAI.Shared.Services;
static void Kontrol(bool sonuc, string ad)
{
    if (!sonuc) throw new Exception("BAŞARISIZ: " + ad);
    Console.WriteLine("OK: " + ad);
}
Kontrol(!AktiviteProfili.Gecerli(null, 0), "Eksik hareket reddedilir");
Kontrol(!AktiviteProfili.Gecerli(0, -1), "Eksik egzersiz reddedilir");
Kontrol(AktiviteProfili.Gecerli(0, 0), "Düzenli egzersiz yapmayan yetişkin seçebilir");
Kontrol(AktiviteProfili.Katsayi(2, 0) > AktiviteProfili.Katsayi(0, 0), "Ayakta çalışma farklı");
Kontrol(AktiviteProfili.Katsayi(0, 2) > AktiviteProfili.Katsayi(0, 0), "Egzersiz farklı");
Kontrol(AktiviteProfili.Enerji(30, 175, 75, "Erkek", 2, 1) > AktiviteProfili.Enerji(30, 175, 75, "Erkek", 0, 0), "Sentetik profil karşılaştırması");
Kontrol(LifReferansi.Bul("Siyah Zeytin") == 1.6, "Siyah zeytin referansı");
Kontrol(Math.Abs(LifReferansi.Bul("Siyah Zeytin")!.Value * 24 / 100 - 0.384) < 0.001, "Gramaj ölçekleme");
Kontrol(LifReferansi.Bul("Haşlanmış Yumurta") == 0, "Bilinen sıfır");
Kontrol(LifReferansi.Bul("Tanımsız tarif") == null, "Bilinmeyen, sıfır değil");
try { AktiviteProfili.Enerji(16, 175, 75, "Erkek", 0, 0); throw new Exception("Yetişkin doğrulaması eksik"); }
catch (ArgumentException) { Console.WriteLine("OK: Yetişkin doğrulama"); }

// Sentetik yetişkin verileriyle aktivite yönteminin sınanması.
var yavas = AktiviteHesaplayici.Bul("17152")!;
var tempolu = AktiviteHesaplayici.Bul("17200")!;
Kontrol(AktiviteHesaplayici.EnerjiTahmini(tempolu, 35, 75, 20) > AktiviteHesaplayici.EnerjiTahmini(yavas, 35, 75, 20), "Aktivite temposu farkli sonuc verir");
Kontrol(AktiviteHesaplayici.EnerjiTahmini(yavas, 35, 75, 40) > AktiviteHesaplayici.EnerjiTahmini(yavas, 35, 75, 20), "Aktivite suresi hesaba katilir");
Kontrol(AktiviteHesaplayici.EnerjiTahmini(AktiviteHesaplayici.Bul("diger")!, 35, 75, 20) == null, "Referanssiz aktivite icin tahmin yok");
Kontrol(AktiviteHesaplayici.EnerjiTahmini(yavas, 70, 75, 20) == null, "Yas araligi disinda tahmin yok");
Kontrol(AktiviteHesaplayici.Bul("bilinmeyen") == null, "Gecersiz aktivite kodu reddedilir");

// Deterministik AI JSON ve tek kullanımlık onay testleri; harici API çağrısı yoktur.
var aiJson = """[{"besinAdi":"Ornek besin","ogunTipi":"Ara Öğün","gramaj":100,"kalori":50,"protein":1,"karbonhidrat":10,"yag":1,"lif":null}]""";
var analiz = GeminiApiServisi.JsonAyristir(aiJson);
Kontrol(analiz.Count == 1 && analiz[0].Lif == null, "AI JSON ve bilinmeyen lif dogru");
try { GeminiApiServisi.JsonAyristir("[{\"besinAdi\":\"x\"}]"); throw new Exception("Eksik JSON kabul edildi"); }
catch (GeminiApiHatasi) { Console.WriteLine("OK: Eksik AI JSON reddedildi"); }
try { GeminiApiServisi.JsonAyristir(aiJson.Replace("\"gramaj\":100", "\"gramaj\":0")); throw new Exception("Gecersiz gramaj kabul edildi"); }
catch (GeminiApiHatasi) { Console.WriteLine("OK: Gecersiz AI gramaji reddedildi"); }
var depo = new AiOnizlemeDeposu(); var zaman = new DateTime(2026, 12, 21); var token = depo.Ekle(1, zaman, "AI Metin", analiz);
Kontrol(depo.Al(token, 2, zaman, new[] { 0 }) == null, "Baska profil onaylayamaz");
Kontrol(depo.Al(token, 1, zaman.AddDays(1), new[] { 0 }) == null, "Baska tarih onaylayamaz");
Kontrol(depo.Al(token, 1, zaman, new[] { 0, 0 }) == null, "Cift indeks reddedildi");
Kontrol(depo.Al(token, 1, zaman, new[] { 0 })?.Sonuclar.Count == 1, "Gecerli onay secili ogunu alir");
Kontrol(depo.Al(token, 1, zaman, new[] { 0 }) == null, "Ayni AI onayi tekrar kullanilamaz");
