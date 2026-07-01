using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NexaFlow.Core.DTOs.Automation;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class SendSlackActionHandler : IActionHandler
    {
        private readonly ISlackService _slack;

        public SendSlackActionHandler(ISlackService slack)
        {
            _slack = slack;
        }

        public string ActionType => "SendSlack";

        public async Task<ActionResult> ExecuteAsync(string actionConfig, TriggerResult triggerResult, Guid tenantId, CancellationToken ct)
        {
            try
            {
                var action = JsonSerializer.Deserialize<SendSlackAction>(actionConfig)
                    ?? throw new InvalidOperationException("Invalid Slack action config");

                var message = action.Message.Replace("{{summary}}", triggerResult.Summary);

                await _slack.SendAsync(message, action.Channel, ct);

                return new ActionResult(true, "Slack message sent");
            }
            catch (Exception ex)
            {
                return new ActionResult(false, $"Slack failed: {ex.Message}");
            }
        }
    }
}
