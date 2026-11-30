using System.Text;
using System.Text.Json;
using Votify.Capas.Lógica_de_negocio.TemplateMethod;
using Microsoft.Extensions.Configuration;
namespace Votify.Capas.Lógica_de_negocio.Adapter
{
    public class GeminiAIAdapter : IGeneradorIA
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        public GeminiAIAdapter(IConfiguration configuration)
            : this(configuration, new HttpClient())
        {
        }

        public GeminiAIAdapter(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;
            _apiKey = configuration["Gemini:ApiKey"] ?? string.Empty;
        }
        public async Task<string> AnalizarFeedbackAsync(string prompt)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";
            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = prompt } } }
                }
            };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode) return string.Empty;
            var jsonResponse = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResponse);
            var text = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
            return text ?? string.Empty;
        }
    }
}