using System;

namespace VitaCoreAI.Entities
{
    public class AktiviteVeSuKaydi : TemelVarlik, IHesaplanabilir
    {
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Today;
        public double IcilenSuMl { get; set; }
        public string EgzersizAdi { get; set; } = "Yürüyüş";
        public int SureDakika { get; set; }
        // Eski kayıtların alanı korunur, yeni hesaplamada kullanılmaz.
        public double DakikaBasiKalori { get; set; }
        public int? AdimSayisi { get; set; }
        public string? AktiviteKodu { get; set; }
        public string? Yogunluk { get; set; }
        public double? Met { get; set; }
        public double? TahminiEnerjiKcal { get; set; }

        public double KaloriHesapla()
        {
            return TahminiEnerjiKcal ?? 0;
        }
    }
}