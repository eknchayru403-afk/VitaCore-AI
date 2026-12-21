using System.Collections.Generic;
using System.Threading.Tasks;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Services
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

    public interface IYapayZekaServisi
    {
        Task<List<AyristirilmisOgunDto>> DogalDildenOgunAyristirAsync(string kullaniciMetni);
        Task<List<AyristirilmisOgunDto>> GorseldenOgunAyristirAsync(byte[] gorselByteDizisi, string mimeType = "image/jpeg");
        Task<string> GunlukDiyetisyenAnaliziYapAsync(Kullanici kullanici, List<OgunKaydi> gunlukOgunler, double toplamSuMl);
        Task<string> MalzemelerleTarifOnerAsync(string malzemeler, double kalanKalori);
    }
}