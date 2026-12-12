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
        public double DakikaBasiKalori { get; set; } = 5.0;

        public double KaloriHesapla()
        {
            return Math.Round(SureDakika * DakikaBasiKalori, 1);
        }
    }
}