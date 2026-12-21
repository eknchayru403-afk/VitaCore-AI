using System;
using System.Collections.Generic;
using VitaCoreAI.Shared.Models;

namespace VitaCoreAI.Shared.DTOs
{
    public class AyristirilmisOgunDto
    {
        public string BesinAdi { get; set; } = string.Empty;
        public string OgunTipi { get; set; } = "Öğle";
        public double Gramaj { get; set; }
        public double Kalori { get; set; }
        public double Protein { get; set; }
        public double Karbonhidrat { get; set; }
        public double Yag { get; set; }
        public double? Lif { get; set; }
    }

    public class AktiviteProfiliDto
    {
        public int? GunlukHareket { get; set; }
        public int? EgzersizSikligi { get; set; }
    }

    public class GunlukOzetDto
    {
        public Kullanici Kullanici { get; set; } = new();
        public DateTime Tarih { get; set; }
        public double AlinanKalori { get; set; }
        public double ToplamProtein { get; set; }
        public double ToplamKarbonhidrat { get; set; }
        public double ToplamYag { get; set; }
        public double ToplamLif { get; set; }
        public int EksikLifKaydi { get; set; }
        public double IcilenSuMl { get; set; }
        public double YakilanKalori { get; set; }
        public int? ToplamAdim { get; set; }
        public int ToplamEgzersizDakika { get; set; }
        public List<AktiviteVeSuKaydi> AktiviteKayitlari { get; set; } = new();
        public List<OgunKaydi> Ogunler { get; set; } = new();
    }

    public class MetinAnalizIstegiDto
    {
        public int KullaniciId { get; set; }
        public string Metin { get; set; } = string.Empty;
        public DateTime Tarih { get; set; } = DateTime.Today;
    }

    public class GorselAnalizIstegiDto
    {
        public int KullaniciId { get; set; }
        public string Base64Gorsel { get; set; } = string.Empty;
        public string MimeType { get; set; } = "image/jpeg";
        public DateTime Tarih { get; set; } = DateTime.Today;
    }

    public class TarifIstegiDto
    {
        public string Malzemeler { get; set; } = string.Empty;
        public double KalanKalori { get; set; }
    }
}