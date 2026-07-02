using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class SlackService : ISlackService
    {
        private readonly HttpClient _http;
        private readonly string _webhookUrl;
        private readonly ILogger<SlackService> _logger;

        public SlackService(HttpClient http, IConfiguration config, ILogger<SlackService> logger)
        {
            _http = http;
            _webhookUrl = config["Integrations:Slack:WebhookUrl"] ?? string.Empty;
            _logger = logger;
        }

        public async Task SendAsync(string message, string? channel, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_webhookUrl))
            {
                _logger.LogWarning("Slack not configured - skipping message");
                return;
            }

            var payload = new
            {
                text = message,
                channel = channel ?? "general"
            };

            var response = await _http.PostAsJsonAsync(_webhookUrl, payload, ct);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Slack webhook failed with status {StatusCode}: {Error}", response.StatusCode, error);
                return;
            }

            _logger.LogInformation("Slack message sent to channel {Channel}", channel ?? "general");
        }
    }
}
