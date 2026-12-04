using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class ChatController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        // Adım 4'teki AddHttpClient() sayesinde IHttpClientFactory buraya gelir.
        // IConfiguration hem appsettings.json'u hem User Secrets'ı okur.
        public ChatController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        // Tarayıcıdan gelen her mesajın şekli
        public class ChatMessage
        {
            public string Role { get; set; }   // "user" = kullanıcı, "model" = bot
            public string Text { get; set; }
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Send([FromBody] List<ChatMessage> messages)
        {
            // 1) Boş istek gelirse reddet
            if (messages == null || messages.Count == 0)
                return BadRequest(new { reply = "Mesaj boş olamaz." });

            // 2) Gemini önceki istekleri hatırlamaz; her seferinde geçmişi göndeririz.
            //    Çok uzamasın diye son 20 mesajı alıyoruz.
            var history = messages.TakeLast(20).ToList();

            // 3) Ayarları oku: ApiKey → User Secrets, Model → appsettings.json
            var apiKey = _configuration["Gemini:ApiKey"];
            var model = _configuration["Gemini:Model"] ?? "gemini-3.5-flash-lite";

            if (string.IsNullOrWhiteSpace(apiKey))
                return StatusCode(500, new { reply = "API anahtarı bulunamadı (User Secrets'ı kontrol et)." });

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

            // 4) Gemini'nin beklediği JSON gövdesini hazırla
            var body = new
            {
                // Botun kişiliği ve kuralları
                systemInstruction = new
                {
                    parts = new[] { new { text = "Sen bir konaklama sitesinin yardımcı asistanısın. Kısa, nazik ve Türkçe cevap ver." } }
                },
                // Sohbet geçmişi
                contents = history.Select(m => new
                {
                    role = m.Role == "model" ? "model" : "user",
                    parts = new[] { new { text = m.Text } }
                })
            };

            // 5) İsteği gönder; anahtar URL'de değil header'da gider
            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(body)
            };
            request.Headers.Add("x-goog-api-key", apiKey);

            var response = await client.SendAsync(request);
            var responseText = await response.Content.ReadAsStringAsync();

            // 6) Hata varsa ayrıntıyı Output penceresine yaz, kullanıcıya sade mesaj göster
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Gemini hata {(int)response.StatusCode}: {responseText}");
                return StatusCode(502, new { reply = "Şu an cevap veremiyorum, lütfen tekrar deneyin." });
            }

            // 7) Cevaptan metni çıkar: candidates[0].content.parts[0].text
            using var json = JsonDocument.Parse(responseText);
            string reply = null;

            if (json.RootElement.TryGetProperty("candidates", out var candidates)
                && candidates.GetArrayLength() > 0
                && candidates[0].TryGetProperty("content", out var content)
                && content.TryGetProperty("parts", out var parts)
                && parts.GetArrayLength() > 0)
            {
                reply = parts[0].GetProperty("text").GetString();
            }

            // Gemini bazen güvenlik filtresi yüzünden cevap üretmez
            return Json(new { reply = reply ?? "Bu soruya cevap veremiyorum." });
        }
    }
}