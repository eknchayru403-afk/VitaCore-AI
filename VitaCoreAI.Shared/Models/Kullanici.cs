using System;

namespace VitaCoreAI.Shared.Models
{
    public class Kullanici : TemelVarlik
    {
        public string AdSoyad { get; set; } = string.Empty;
        public int Yas { get; set; } = 22;
        public string Cinsiyet { get; set; } = "Kadın";
        public double BoyCm { get; set; } = 168;
        public double KiloKg { get; set; } = 60;
        public string Hedef { get; set; } = "Kilo Koruma";
        public int? GunlukHareket { get; set; }
        public int? EgzersizSikligi { get; set; }

        public double GunlukKaloriHedefi { get; set; } = 2000;
        public double GunlukProteinHedefi { get; set; } = 120;
        public double GunlukKarbonhidratHedefi { get; set; } = 220;
        public double GunlukYagHedefi { get; set; } = 65;
        public double GunlukLifHedefi { get; set; } = 28;
        public double GunlukSuHedefiMl { get; set; } = 2100;

        public double BmiHesapla()
        {
            double boyMetre = BoyCm / 100.0;
            return boyMetre > 0 ? Math.Round(KiloKg / (boyMetre * boyMetre), 1) : 0;
        }
    }
}