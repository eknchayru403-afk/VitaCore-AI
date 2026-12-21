using System;

namespace VitaCoreAI.Shared.Models
{
    public class OgunKaydi : TemelVarlik
    {
        public int KullaniciId { get; set; }
        public int BesinId { get; set; }
        public Besin? Besin { get; set; }
        public string OgunTipi { get; set; } = "Öğle";
        public double Gramaj { get; set; }
        public double ToplamKalori { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Today;
    }
}