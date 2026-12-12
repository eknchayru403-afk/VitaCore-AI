using System;
using System.Collections.Generic;

namespace VitaCoreAI.Entities
{
    public class Kullanici : TemelVarlik
    {
        private double _boyCm;
        private double _kiloKg;

        public string AdSoyad { get; set; } = string.Empty;
        public int Yas { get; set; }
        public string Cinsiyet { get; set; } = "Kadın"; // Kadın / Erkek
        public string Hedef { get; set; } = "Kilo Koruma"; // Kilo Verme / Kilo Alma / Kilo Koruma

        public double BoyCm
        {
            get => _boyCm;
            set
            {
                if (value < 50 || value > 250)
                    throw new ArgumentException("Boy değeri 50 cm ile 250 cm arasında olmalıdır.");
                _boyCm = value;
            }
        }

        public double KiloKg
        {
            get => _kiloKg;
            set
            {
                if (value < 20 || value > 350)
                    throw new ArgumentException("Kilo değeri 20 kg ile 350 kg arasında olmalıdır.");
                _kiloKg = value;
            }
        }

        public double GunlukKaloriHedefi { get; set; }
        public double GunlukSuHedefiMl { get; set; } = 2500;

        // İlişkiler (Navigation Properties)
        public ICollection<OgunKaydi> OgunKayitlari { get; set; } = new List<OgunKaydi>();
        public ICollection<AktiviteVeSuKaydi> AktiviteKayitlari { get; set; } = new List<AktiviteVeSuKaydi>();

        // Vücut Kitle İndeksi (BMI) hesaplayan metot
        public double BmiHesapla()
        {
            double boyMetre = BoyCm / 100.0;
            return Math.Round(KiloKg / (boyMetre * boyMetre), 2);
        }
    }
}