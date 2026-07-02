using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly HttpClient _http;
        private readonly string _accessToken;
        private readonly string _phoneNumberId;
        private readonly ILogger<WhatsAppService> _logger;

        private const string BaseUrl = "https://graph.facebook.com/v18.0";

        public WhatsAppService(
            HttpClient http,
            IConfiguration config,
            ILogger<WhatsAppService> logger)
        {
            _http = http;
            _accessToken = config["Integrations:WhatsApp:AccessToken"] ?? string.Empty;
            _phoneNumberId = config["Integrations:WhatsApp:PhoneNumberId"] ?? string.Empty;
            _logger = logger;
        }

        public async Task SendMessageAsync(string to, string message, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_accessToken) || string.IsNullOrWhiteSpace(_phoneNumberId))
            {
                _logger.LogWarning("WhatsApp not configured - skipping message");
                return;
            }

            var phone = to.StartsWith("+") ? to.Substring(1) : to;

            var payload = new
            {
                messaging_product = "whatsapp",
                to = phone,
                type = "text",
                text = new { body = message }
            };

            var url = $"{BaseUrl}/{_phoneNumberId}/messages";

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(payload)
            };

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _http.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("WhatsApp API failed with status {StatusCode}: {Error}", response.StatusCode, error);
                return;
            }

            _logger.LogInformation("WhatsApp sent to {Phone}", phone);
        }
    }
}
