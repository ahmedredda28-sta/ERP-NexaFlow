using System.Threading;
using System.Threading.Tasks;
using NexaFlow.Core.Entities;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public interface ITriggerHandler
    {
        TriggerType TriggerType { get; }

        Task<TriggerResult?> EvaluateAsync(WorkflowRule rule, CancellationToken ct);
    }

    public record TriggerResult(
        string Summary,
        Dictionary<string, object> Data
    );
}
