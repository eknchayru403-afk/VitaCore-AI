using System.Collections.Generic;

namespace VitaCoreAI.Entities
{
    public class Besin : TemelVarlik
    {
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty; // Kahvaltılık, Ana Yemek, Meyve, İçecek vb.
        public double Kalori100g { get; set; }
        public double Protein100g { get; set; }
        public double Karbonhidrat100g { get; set; }
        public double Yag100g { get; set; }
        public double? Lif100g { get; set; }

        public ICollection<OgunKaydi> OgunKayitlari { get; set; } = new List<OgunKaydi>();
    }
}