using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NexaFlow.Core.DTOs.Automation;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class SendWhatsAppActionHandler : IActionHandler
    {
        private readonly IWhatsAppService _whatsApp;

        public SendWhatsAppActionHandler(IWhatsAppService whatsApp)
        {
            _whatsApp = whatsApp;
        }

        public string ActionType => "SendWhatsApp";

        public async Task<ActionResult> ExecuteAsync(string actionConfig, TriggerResult triggerResult, Guid tenantId, CancellationToken ct)
        {
            try
            {
                var action = JsonSerializer.Deserialize<SendWhatsAppAction>(actionConfig)
                    ?? throw new InvalidOperationException("Invalid WhatsApp action config");

                var message = action.Message
                    .Replace("{{summary}}", triggerResult.Summary)
                    .Replace("{{timestamp}}", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

                await _whatsApp.SendMessageAsync(action.To, message, ct);

                return new ActionResult(true, $"WhatsApp sent to {action.To}");
            }
            catch (Exception ex)
            {
                return new ActionResult(false, $"WhatsApp failed: {ex.Message}");
            }
        }
    }
}
