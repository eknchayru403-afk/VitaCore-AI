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
        public string Cinsiyet { get; set; } = "Kadın";
        public string Hedef { get; set; } = "Kilo Koruma";
        public int? GunlukHareket { get; set; }
        public int? EgzersizSikligi { get; set; }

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

        // Kişiye özel dinamik hesaplanan tüm günlük hedefler
        public double GunlukKaloriHedefi { get; set; }
        public double GunlukProteinHedefi { get; set; }
        public double GunlukKarbonhidratHedefi { get; set; }
        public double GunlukYagHedefi { get; set; }
        public double GunlukLifHedefi { get; set; }
        public double GunlukSuHedefiMl { get; set; }

        public ICollection<OgunKaydi> OgunKayitlari { get; set; } = new List<OgunKaydi>();
        public ICollection<AktiviteVeSuKaydi> AktiviteKayitlari { get; set; } = new List<AktiviteVeSuKaydi>();

        public double BmiHesapla()
        {
            double boyMetre = BoyCm / 100.0;
            return Math.Round(KiloKg / (boyMetre * boyMetre), 2);
        }
    }
}