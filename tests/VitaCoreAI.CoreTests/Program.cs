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

// Masaüstü öğün anlık görüntüsü (sentetik katalog); eski kayıt korunur.
var b = new VitaCoreAI.Entities.Besin { Ad = "Örnek", Kategori = "Demo", Kalori100g = 200, Protein100g = 10, Karbonhidrat100g = 20, Yag100g = 5, Lif100g = 4 };
var o = new VitaCoreAI.Entities.OgunKaydi { Gramaj = 50, Besin = b };
Kontrol(o.KaloriHesapla() == 100 && o.ProteinHesapla() == 5 && o.LifHesapla() == 2, "Masaustu gramaj ve snapshot");
b.Kalori100g = 500; b.Protein100g = 50; b.Lif100g = null; b.Ad = "Degisen";
Kontrol(o.KaloriHesapla() == 100 && o.ProteinHesapla() == 5 && o.LifHesapla() == 2 && o.KayitBesinAdi == "Örnek", "Katalog degisikligi eski ogunu etkilemez");
o.Gramaj = 150;
Kontrol(o.KaloriHesapla() == 300 && o.ProteinHesapla() == 15 && o.LifHesapla() == 6, "Ogun duzenleme kayit anini kullanir");
var eksikLif = new VitaCoreAI.Entities.OgunKaydi { Gramaj = 100, Besin = b };
eksikLif.KaloriHesapla();
Kontrol(eksikLif.LifHesapla() == null, "Masaustu bilinmeyen lif sifir olmaz");
var eskiHareket = new VitaCoreAI.Entities.AktiviteVeSuKaydi { SureDakika = 30, DakikaBasiKalori = 6.5 };
Kontrol(eskiHareket.TahminiEnerjiKcal == null && eskiHareket.KaloriHesapla() == 0, "Eski sabit aktivite tahmini kullanilmaz");
var hareket = new VitaCoreAI.Entities.AktiviteVeSuKaydi { TahminiEnerjiKcal = 75.5 };
Kontrol(hareket.KaloriHesapla() == 75.5, "Kaydedilen aktivite tahmini korunur");
Kontrol(LifReferansi.Bul("Yulaf Ezmesi") == 10.1 && LifReferansi.Bul("Nohut (Haşlanmış)") == 7.6 && LifReferansi.Bul("Çilek") == 2.0, "Yeni sade besin referanslari");

Kontrol(LifReferansi.Bul("Pirinç Pilavı") == 0.4, "Pirinc lif referansi");
Kontrol(LifReferansi.Bul("Kuru Fasulye (Pişmiş)") == 6.4, "Fasulye lif referansi");
Kontrol(LifReferansi.Bul("Omlet (Sade)") == 0, "Omlet lif referansi");
Kontrol(LifReferansi.Bul("Pirinç Pilavı (Tereyağlı)") == null, "Belirsiz tarif kontrolu");
