namespace VitaCoreAI.Shared.Models
{
    public class Besin : TemelVarlik
    {
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = "Genel";
        public double Kalori100g { get; set; }
        public double Protein100g { get; set; }
        public double Karbonhidrat100g { get; set; }
        public double Yag100g { get; set; }
        public double? Lif100g { get; set; }
    }
}