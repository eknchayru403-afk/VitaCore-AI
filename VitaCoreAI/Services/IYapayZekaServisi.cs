using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Services
{
    public class AyristirilmisOgunDto
    {
        [JsonRequired]
        public string BesinAdi { get; set; } = string.Empty;
        [JsonRequired]
        public string OgunTipi { get; set; } = "Öğle";
        [JsonRequired]
        public double Gramaj { get; set; }
        [JsonRequired]
        public double Kalori { get; set; }
        [JsonRequired]
        public double Protein { get; set; }
        [JsonRequired]
        public double Karbonhidrat { get; set; }
        [JsonRequired]
        public double Yag { get; set; }
        [JsonRequired]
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