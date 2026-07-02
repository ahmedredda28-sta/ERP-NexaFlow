using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.DTOs.Chatbot;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class OllamaService : IChatbotService
    {
        private readonly HttpClient _http;
        private readonly ChatContextBuilder _contextBuilder;
        private readonly string _model;
        private readonly ILogger<OllamaService> _logger;

        public OllamaService(HttpClient http, ChatContextBuilder contextBuilder, IConfiguration config, ILogger<OllamaService> logger)
        {
            _http = http;
            _model = config["OllamaSettings:Model"] ?? "llama3.2";
            _contextBuilder = contextBuilder;
            _logger = logger;
        }

        public async Task<ChatResponseDto> ChatAsync(ChatRequestDto request, CancellationToken ct = default)
        {
            try
            {
                var systemContext = await _contextBuilder.BuildContextAsync(ct);

                var messages = new List<object>
                {
                    new { role = "system", content = systemContext },
                };

                foreach (var historyMessage in request.History.TakeLast(10))
                {
                    messages.Add(new { role = historyMessage.Role, content = historyMessage.Content });
                }

                messages.Add(new { role = "user", content = request.Message });

                var payload = new
                {
                    model = _model,
                    messages,
                    stream = false,
                    options = new { temperature = 0.7, num_predict = 200 }
                };

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(TimeSpan.FromSeconds(30));

                var response = await _http.PostAsJsonAsync("http://localhost:11434/api/chat", payload, cts.Token);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Ollama returned {StatusCode}", response.StatusCode);
                    return new ChatResponseDto("Ollama service unavailable", DateTime.UtcNow, false, "Ollama service unavailable");
                }

                var result = await response.Content.ReadFromJsonAsync<ChatResponsePayload>(cts.Token);
                var message = result?.Message?.Content ?? "No response";

                return new ChatResponseDto(message, DateTime.UtcNow, true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to query Ollama");
                return new ChatResponseDto("Unable to answer right now", DateTime.UtcNow, false, ex.Message);
            }
        }

        private sealed class ChatResponsePayload
        {
            public MessagePayload? Message { get; set; }
        }

        private sealed class MessagePayload
        {
            public string Content { get; set; } = string.Empty;
        }
    }
}
