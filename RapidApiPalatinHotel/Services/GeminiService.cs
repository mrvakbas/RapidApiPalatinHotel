using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RapidApiPalatinHotel.Services
{
    public class GenerateContentRequest
    {
        [JsonPropertyName("contents")]
        public IEnumerable<Content> Contents { get; set; } = new List<Content>();

    }

    public class Content
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";

        [JsonPropertyName("parts")]
        public IEnumerable<Part> Parts { get; set; } = new List<Part>();
    }

    public class Part
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
    }

    public class GeminiService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public GeminiService(HttpClient http, IConfiguration config, HttpClient httpClient, IConfiguration configuration)
        {
            _http = http;
            _apiKey = config["Gemini:ApiKey"] ?? "AIzaSyAaWir4WMZCSY9-PYstz5RjKPHrJ-VKGR8";
            _model = config["Gemini:Model"] ?? "gemini-2.5-flash-lite";
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> GenerateItineraryAsync(string city, int stops = 3)
        {
            var url = $"https://generativelanguage.googleapis.com/v1/models/{_model}:generateContent?key={_apiKey}";

            var promptText = $@"{city} için {stops} maddelik gezi rotası oluştur. Her madde kısa başlık + açıklama + ipucu içersin. Cevabı JSON array olarak döndür. Alanlar: title, description, tip.";

            var body = new GenerateContentRequest
            {
                Contents = new List<Content>
            {
                new Content
                {
                    Role = "user",
                    Parts = new List<Part>
                    {
                        new Part { Text = promptText }
                    }
                }
            }
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(body, options);
            var req = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var res = await _http.SendAsync(req);
            var resString = await res.Content.ReadAsStringAsync();

            if (!res.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini API error: {res.StatusCode} - {resString}");

            return resString;
        }

        public async Task<string> GenerateFoodSuggestionAsync()
        {
            var apiKey = _configuration["Gemini:ApiKey"];
            var model = _configuration["Gemini:Model"];
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            // Rastgelelik ve lezzet odaklı prompt
            var promptText = @"
        Sen dünyaca ünlü bir şefsin. Otel misafirleri için 'Günün Yemeği' olarak sunulabilecek, 
        Türk veya Dünya mutfağından çok lezzetli, popüler bir yemek seç.
        
        Yanıtı sadece aşağıdaki JSON formatında ver. Markdown etiketi kullanma.
        {
            ""yemekAdi"": ""Yemeğin Adı"",
            ""aciklama"": ""Yemeği betimleyen, iştah kabartıcı 2 cümlelik açıklama"",
            ""mutfak"": ""Hangi ülkenin mutfağı olduğu (Örn: Türk Mutfağı, İtalyan Mutfağı)""
        }
        Lütfen Türkçe yanıt ver.";

            var requestBody = new
            {
                contents = new[]
                {
            new { parts = new[] { new { text = promptText } } }
        }
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadAsStringAsync();
        }

    }
}