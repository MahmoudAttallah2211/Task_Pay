using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TASK_Pay.Models;

namespace PaymobSubscriptionTask.Services
{
    public class PaymobService
    {
        private readonly HttpClient _httpClient;
        private readonly PaymobSettings _settings;

        public PaymobService(HttpClient httpClient, IOptions<PaymobSettings> options)
        {
            _httpClient = httpClient;
            _settings = options.Value;
        }

        // دالة مساعدة للطلب
        private async Task<string> SendRequestAsync(string endpoint, object payload, string token = null)
        {
            var url = $"{_settings.BaseUrl}{endpoint}";

            var jsonContent = JsonSerializer.Serialize(payload);
            var content = new StringContent(
                jsonContent,
                Encoding.UTF8,
                "application/json");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _httpClient.PostAsync(url, content);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"API Error: {response.StatusCode}\nDetails: {responseBody}");
            }

            return responseBody;
        }

        // 1️⃣ الحصول على التوكن
        public async Task<string> GetAuthTokenAsync()
        {
            var payload = new { api_key = _settings.ApiKey };
            // Correct: /auth/tokens does NOT need /api/
            var response = await SendRequestAsync("/auth/tokens", payload);

            using var doc = JsonDocument.Parse(response);
            return doc.RootElement.GetProperty("token").GetString();
        }

        // 2️⃣ إنشاء خطة الاشتراك (تم إصلاح الـ 404 بإضافة الحقول الناقصة)
        public async Task<int> CreateSubscriptionPlanAsync(string token, string name, int amountCents, string webhookUrl)
        {
            // BaseUrl المظبوط للتست
            var endpoint = "acceptance/subscription/plans"; // endpoint حسب Docs
            var url = $"{_settings.BaseUrl.TrimEnd('/')}/{endpoint}";

            // Payload بالتست Integration ID اللي الشركة مفعلهولك
            var payload = new
            {
                name = name,
                amount_cents = amountCents,
                currency = "EGP",
                interval = "month",
                description = name,
                integration_id = 5516798,  // 3DS Test
                webhook = webhookUrl
            };

            // Debug: URL و payload
            Console.WriteLine("POST URL: " + url);
            Console.WriteLine("Payload: " + JsonSerializer.Serialize(payload));

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _httpClient.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"API Error: {response.StatusCode}\nDetails: {responseBody}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            return doc.RootElement.GetProperty("id").GetInt32(); // هيرجع planId
        }
        // 3️⃣ إنشاء اشتراك
        public async Task<string> CreateSubscriptionAsync(string token, int planId, string firstName, string lastName, string email, string phone)
        {
            var payload = new
            {
                token = token,
                plan_id = planId,
                integration_id = _settings.IntegrationIdMOTO,
                first_name = firstName,
                last_name = lastName,
                email = email,
                phone_number = phone
            };

            // Subscription تحتوي على /api
            var response = await SendRequestAsync("/api/subscription", payload);

            using var doc = JsonDocument.Parse(response);
            return doc.RootElement.GetProperty("url").GetString();
        }
    }
}