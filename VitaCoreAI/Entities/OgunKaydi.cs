using System;

namespace VitaCoreAI.Entities
{
    public class OgunKaydi : TemelVarlik, IHesaplanabilir
    {
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public int BesinId { get; set; }
        public Besin? Besin { get; set; }

        public string OgunTipi { get; set; } = "Sabah"; // Sabah, Öğle, Akşam, Ara Öğün
        public double Gramaj { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Today;
        public double ToplamKalori { get; set; }

        public double KaloriHesapla()
        {
            if (Besin == null) return ToplamKalori;
            ToplamKalori = Math.Round((Besin.Kalori100g / 100.0) * Gramaj, 1);
            return ToplamKalori;
        }
    }
}