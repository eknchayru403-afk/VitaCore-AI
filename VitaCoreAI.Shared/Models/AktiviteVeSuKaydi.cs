using System;

namespace VitaCoreAI.Shared.Models
{
    public class AktiviteVeSuKaydi : TemelVarlik
    {
        public int KullaniciId { get; set; }
        public string EgzersizAdi { get; set; } = string.Empty;
        public int SureDakika { get; set; }
        public double DakikaBasiKalori { get; set; } = 6.5;
        public double IcilenSuMl { get; set; }
        public int? AdimSayisi { get; set; }
        public string? AktiviteKodu { get; set; }
        public string? Yogunluk { get; set; }
        public double? Met { get; set; }
        public double? TahminiEnerjiKcal { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Today;

        // Eski sabit dakika başı değerleri yeni tahmin olarak kullanılmaz.
        public double YakilanKaloriHesapla() => TahminiEnerjiKcal ?? 0;
    }
}