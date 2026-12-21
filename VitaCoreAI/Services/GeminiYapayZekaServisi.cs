using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Services
{
    public class GeminiYapayZekaServisi : IYapayZekaServisi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        private readonly string[] _modeller = new[]
 {
    "gemini-3.5-flash-lite",
    "gemini-3-flash",
    "gemini-3.5-pro"
};
        public GeminiYapayZekaServisi()
        {
            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(35) };
            _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
        }

        private async Task<string> GeminiIstegiGonderAsync(object requestBody)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                throw new InvalidOperationException(
                    "GEMINI_API_KEY ortam değişkeni bulunamadı. Lütfen PowerShell'de [Environment]::SetEnvironmentVariable(\"GEMINI_API_KEY\", \"ANAHTARINIZ\", \"User\") komutunu çalıştırıp Visual Studio'yu yeniden başlatın.");
            }

            string jsonPayload = JsonSerializer.Serialize(requestBody);
            string sonHata = string.Empty;
            foreach (var model in _modeller)
            {
                for (int deneme = 1; deneme <= 3; deneme++)
                {
                    string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}";
                    using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                    string responseText = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using JsonDocument doc = JsonDocument.Parse(responseText);
                        string? yanit = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString();

                        return yanit ?? string.Empty;
                    }

                    sonHata = $"Model ({model}) Hatası ({(int)response.StatusCode}): {responseText}";

                    if ((int)response.StatusCode == 503 || (int)response.StatusCode == 429)
                    {
                        await Task.Delay(2000 * deneme); // 2 sn, sonra 4 sn bekleyip tekrar dener
                        continue;
                    }

                    break;
                }
            }
            throw new Exception($"Tüm yapay zeka modelleri şu an yoğun veya erişilemiyor.\nDetay: {sonHata}");
        }

        private async Task<string> MetinIstegiGonderAsync(string prompt, bool jsonModu = false)
        {
            object requestBody = jsonModu
                ? new
                {
                    contents = new[] { new { parts = new[] { new { text = prompt } } } },
                    generationConfig = new { responseMimeType = "application/json" }
                }
                : new
                {
                    contents = new[] { new { parts = new[] { new { text = prompt } } } }
                };

            return await GeminiIstegiGonderAsync(requestBody);
        }

        public async Task<List<AyristirilmisOgunDto>> DogalDildenOgunAyristirAsync(string kullaniciMetni)
        {
            string prompt = $@"
Sen bir beslenme veri ayrıştırıcısısın. Kullanıcının yazdığı yemek cümlesini analiz et ve içindeki her bir besini tahmini gramajı ve toplam besin değerleriyle (Lif gram olarak, bilinmiyorsa null) birlikte JSON dizisi olarak döndür.
Öğün tipi sadece şunlardan biri olabilir: ""Sabah"", ""Öğle"", ""Akşam"", ""Ara Öğün"".

Kullanıcı metni: ""{kullaniciMetni}""

Döndüreceğin JSON formatı tam olarak şu şemada bir dizi (array) olmalı:
[
  {{
    ""BesinAdi"": ""Haşlanmış Yumurta"",
    ""OgunTipi"": ""Sabah"",
    ""Gramaj"": 100,
    ""Kalori"": 155,
    ""Protein"": 13,
    ""Karbonhidrat"": 1.1,
    ""Yag"": 11,
    ""Lif"": 0
  }}
]";

            string jsonYanit = await MetinIstegiGonderAsync(prompt, jsonModu: true);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<AyristirilmisOgunDto>>(jsonYanit, options) ?? new List<AyristirilmisOgunDto>();
        }

        public async Task<List<AyristirilmisOgunDto>> GorseldenOgunAyristirAsync(byte[] gorselByteDizisi, string mimeType = "image/jpeg")
        {
            string base64Gorsel = Convert.ToBase64String(gorselByteDizisi);

            string prompt = @"
Bu fotoğraftaki tabağı / yiyecekleri uzman bir diyetisyen gözüyle analiz et.
Fotoğrafta görünen her bir yiyeceği ayrı ayrı tespit et, porsiyon boyutuna göre tahmini gramajını ve toplam kalori, protein, karbonhidrat, yağ ve lif (bilinmiyorsa null) değerlerini hesapla.
Öğün tipi sadece şunlardan biri olabilir: ""Sabah"", ""Öğle"", ""Akşam"", ""Ara Öğün"". (Yemeğin türüne göre en uygun öğünü seç).
Eğer fotoğrafta hiçbir yiyecek veya içecek yoksa boş dizi [] döndür.

Döndüreceğin JSON formatı tam olarak şu şemada bir dizi (array) olmalı:
[
  {
    ""BesinAdi"": ""Izgara Tavuk Göğsü"",
    ""OgunTipi"": ""Öğle"",
    ""Gramaj"": 150,
    ""Kalori"": 248,
    ""Protein"": 46.5,
    ""Karbonhidrat"": 0,
    ""Yag"": 5.4,
    ""Lif"": 0
  }
]";

            object requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt },
                            new
                            {
                                inline_data = new
                                {
                                    mime_type = mimeType,
                                    data = base64Gorsel
                                }
                            }
                        }
                    }
                },
                generationConfig = new { responseMimeType = "application/json" }
            };

            string jsonYanit = await GeminiIstegiGonderAsync(requestBody);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<AyristirilmisOgunDto>>(jsonYanit, options) ?? new List<AyristirilmisOgunDto>();
        }

        public async Task<string> GunlukDiyetisyenAnaliziYapAsync(Kullanici kullanici, List<OgunKaydi> gunlukOgunler, double toplamSuMl)
        {
            string ogunListesiMetni = gunlukOgunler.Any()
                ? string.Join("\n", gunlukOgunler.Select(o => $"- {o.OgunTipi}: {o.Besin?.Ad ?? "Besin"} ({o.Gramaj}g) -> {o.ToplamKalori} kcal"))
                : "Henüz öğün kaydı girilmemiş.";

            double alinanKalori = gunlukOgunler.Sum(o => o.ToplamKalori);

            string prompt = $@"
Sen uzman, motive edici ve bilimsel konuşan bir Türk diyetisyensin. Aşağıdaki kullanıcı verilerine göre kısa, maddeli ve uygulanabilir bir günlük değerlendirme yap (en fazla 180 kelime):

Kullanıcı: {kullanici.AdSoyad}, {kullanici.Yas} yaş, {kullanici.BoyCm} cm, {kullanici.KiloKg} kg (BMI: {kullanici.BmiHesapla()})
Hedef: {kullanici.Hedef}
Günlük Kalori Hedefi: {kullanici.GunlukKaloriHedefi} kcal | Bugün Alınan: {alinanKalori} kcal
Günlük Su Hedefi: {kullanici.GunlukSuHedefiMl} ml | Bugün İçilen: {toplamSuMl} ml

Bugün Yenilenler:
{ogunListesiMetni}

Lütfen:
1. Mevcut durumu (kalori ve su dengesini) kısaca yorumla.
2. Günün geri kalanı için somut 2 beslenme önerisi ver.";

            return await MetinIstegiGonderAsync(prompt, jsonModu: false);
        }

        public async Task<string> MalzemelerleTarifOnerAsync(string malzemeler, double kalanKalori)
        {
            string prompt = $@"
Elimdeki malzemeler: {malzemeler}
Kalan kalori hakkım: yaklaşık {kalanKalori} kcal.

Bu malzemeleri kullanarak kalan kalori hedefime uygun, pratik ve sağlıklı 1 yemek tarifi öner. Malzeme ölçülerini, yaklaşık kalorisini ve kısa hazırlanışını maddeler halinde yaz.";

            return await MetinIstegiGonderAsync(prompt, jsonModu: false);
        }
    }
}