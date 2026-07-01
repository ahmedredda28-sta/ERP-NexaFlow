using System.Threading;
using System.Threading.Tasks;
using NexaFlow.Core.Entities;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class ScheduledTriggerHandler : ITriggerHandler
    {
        public TriggerType TriggerType => TriggerType.ScheduledDaily;

        public Task<TriggerResult?> EvaluateAsync(WorkflowRule rule, CancellationToken ct)
        {
            return Task.FromResult<TriggerResult?>(new TriggerResult(
                Summary: "Scheduled trigger executed",
                Data: new Dictionary<string, object> { ["scheduled"] = true }));
        }
    }
}
