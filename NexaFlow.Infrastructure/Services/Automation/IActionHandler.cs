using System;
using System.Threading;
using System.Threading.Tasks;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public interface IActionHandler
    {
        string ActionType { get; }

        Task<ActionResult> ExecuteAsync(
            string actionConfig,
            TriggerResult triggerResult,
            Guid tenantId,
            CancellationToken ct);
    }

    public record ActionResult(
        bool Success,
        string Message
    );
}
