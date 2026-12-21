using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VitaCoreAI.Shared.DTOs;

namespace VitaCoreAI.API.Services
{
    public class GeminiApiServisi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string[] _modeller = { "gemini-3.5-flash-lite", "gemini-3-flash", "gemini-3.5-pro" };

        public GeminiApiServisi(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
        }

        private async Task<string> IstekGonderAsync(object requestBody)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
                throw new InvalidOperationException("GEMINI_API_KEY ortam değişkeni tanımlı değil.");

            string jsonPayload = JsonSerializer.Serialize(requestBody);
            string sonHata = "";

            foreach (var model in _modeller)
            {
                for (int deneme = 1; deneme <= 3; deneme++)
                {
                    string url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}";
                    using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    var response = await _httpClient.PostAsync(url, content);
                    string responseText = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        using var doc = JsonDocument.Parse(responseText);
                        return doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString() ?? string.Empty;
                    }

                    sonHata = $"({model} - {(int)response.StatusCode}): {responseText}";
                    if ((int)response.StatusCode == 503 || (int)response.StatusCode == 429)
                    {
                        await Task.Delay(2000 * deneme);
                        continue;
                    }
                    break;
                }
            }
            throw new Exception($"AI servisine ulaşılamadı: {sonHata}");
        }

        private static List<AyristirilmisOgunDto> JsonAyristir(string hamMetin)
        {
            string temiz = hamMetin.Replace("```json", "").Replace("```", "").Trim();
            int bas = temiz.IndexOf('[');
            int son = temiz.LastIndexOf(']');
            if (bas >= 0 && son > bas) temiz = temiz.Substring(bas, son - bas + 1);

            return JsonSerializer.Deserialize<List<AyristirilmisOgunDto>>(temiz,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }

        public async Task<List<AyristirilmisOgunDto>> MetindenOgunAyristirAsync(string cumle)
        {
            string prompt = $"Aşağıdaki Türkçe beslenme cümlesindeki yiyecekleri ayrıştır ve SADECE JSON dizisi döndür. Alanlar: BesinAdi, OgunTipi (Sabah/Öğle/Akşam/Ara Öğün), Gramaj, Kalori, Protein, Karbonhidrat, Yag, Lif (bilinmiyorsa null). Cümle: \"{cumle}\"";
            var body = new { contents = new[] { new { parts = new object[] { new { text = prompt } } } } };
            return JsonAyristir(await IstekGonderAsync(body));
        }

        public async Task<List<AyristirilmisOgunDto>> GorseldenOgunTaniAsync(string base64, string mimeType)
        {
            string prompt = "Bu fotoğraftaki tüm yiyecek ve içecekleri tespit et, porsiyon gramajlarını tahmin et ve SADECE JSON dizisi döndür. Alanlar: BesinAdi, OgunTipi (Sabah/Öğle/Akşam/Ara Öğün), Gramaj, Kalori, Protein, Karbonhidrat, Yag, Lif (bilinmiyorsa null).";
            var body = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt },
                            new { inline_data = new { mime_type = mimeType, data = base64 } }
                        }
                    }
                }
            };
            return JsonAyristir(await IstekGonderAsync(body));
        }

        public async Task<string> DiyetisyenVeTarifAnaliziAsync(string prompt)
        {
            var body = new { contents = new[] { new { parts = new object[] { new { text = prompt } } } } };
            return await IstekGonderAsync(body);
        }
    }
}