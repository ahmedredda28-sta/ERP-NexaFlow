using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.DTOs.Automation;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class SendEmailActionHandler : IActionHandler
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<SendEmailActionHandler> _logger;

        public SendEmailActionHandler(IEmailService emailService, ILogger<SendEmailActionHandler> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        public string ActionType => "SendEmail";

        public async Task<ActionResult> ExecuteAsync(string actionConfig, TriggerResult triggerResult, Guid tenantId, CancellationToken ct)
        {
            try
            {
                var action = JsonSerializer.Deserialize<SendEmailAction>(actionConfig)
                    ?? throw new InvalidOperationException("Invalid email action config");

                var body = action.Body
                    .Replace("{{summary}}", triggerResult.Summary)
                    .Replace("{{timestamp}}", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

                await _emailService.SendAsync(action.To, action.Subject, body, ct);

                return new ActionResult(true, $"Email sent to {action.To}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email");
                return new ActionResult(false, $"Email failed: {ex.Message}");
            }
        }
    }
}
