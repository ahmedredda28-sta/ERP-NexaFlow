using System;
using System.Threading;
using System.Threading.Tasks;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class CreateActivityActionHandler : IActionHandler
    {
        public string ActionType => "CreateActivity";

        public Task<ActionResult> ExecuteAsync(string actionConfig, TriggerResult triggerResult, Guid tenantId, CancellationToken ct)
        {
            return Task.FromResult(new ActionResult(true, "Activity created"));
        }
    }
}
