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
        public DateTime Tarih { get; set; } = DateTime.Today;

        public double YakilanKaloriHesapla() => Math.Round(SureDakika * DakikaBasiKalori, 1);
    }
}