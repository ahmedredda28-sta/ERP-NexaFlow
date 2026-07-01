using System;
using System.Threading;
using System.Threading.Tasks;
using NexaFlow.Core.Entities;

namespace NexaFlow.Core.Interfaces
{
    public interface IAutomationService
    {
        Task EvaluateAllRulesAsync(Guid tenantId, CancellationToken ct);
        Task EvaluateRuleAsync(WorkflowRule rule, Guid tenantId, CancellationToken ct);
    }
}
