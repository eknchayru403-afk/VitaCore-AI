using System;

namespace VitaCoreAI.Entities
{
    public class OgunKaydi : TemelVarlik, IHesaplanabilir
    {
        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }
        public int BesinId { get; set; }
        public Besin? Besin { get; set; }
        public string OgunTipi { get; set; } = "Sabah";
        public double Gramaj { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Today;
        public double ToplamKalori { get; set; }

        // Katalog düzenlemeleri geçmiş kayıtların besin değerlerini değiştirmemeli.
        public string? KayitBesinAdi { get; set; }
        public string? KayitKategori { get; set; }
        public string? KayitDegerKaynak { get; set; }
        public double? KayitKalori100g { get; set; }
        public double? KayitProtein100g { get; set; }
        public double? KayitKarbonhidrat100g { get; set; }
        public double? KayitYag100g { get; set; }
        public double? KayitLif100g { get; set; }

        public void BesinDegerleriniSakla(Besin besin)
        {
            if (KayitDegerKaynak != null) return;
            KayitBesinAdi = besin.Ad;
            KayitKategori = besin.Kategori;
            KayitDegerKaynak = "Kayıt anındaki katalog";
            KayitKalori100g = besin.Kalori100g;
            KayitProtein100g = besin.Protein100g;
            KayitKarbonhidrat100g = besin.Karbonhidrat100g;
            KayitYag100g = besin.Yag100g;
            KayitLif100g = besin.Lif100g;
        }

        public double KaloriHesapla()
        {
            if (KayitDegerKaynak == null && Besin != null) BesinDegerleriniSakla(Besin);
            if (KayitKalori100g.HasValue)
                ToplamKalori = Math.Round(KayitKalori100g.Value * Gramaj / 100.0, 1);
            return ToplamKalori;
        }
        public double? ProteinHesapla() => KayitProtein100g * Gramaj / 100.0;
        public double? KarbonhidratHesapla() => KayitKarbonhidrat100g * Gramaj / 100.0;
        public double? YagHesapla() => KayitYag100g * Gramaj / 100.0;
        public double? LifHesapla() => KayitLif100g * Gramaj / 100.0;
    }
}
