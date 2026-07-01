using System;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class WorkflowLog : TenantEntity
    {
        public Guid RuleId { get; set; }
        public WorkflowRule Rule { get; set; } = null!;
        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
        public WorkflowLogStatus Status { get; set; }
        public string Details { get; set; } = string.Empty;
        public string? TriggerData { get; set; }
    }

    public enum WorkflowLogStatus
    {
        Success,
        PartialSuccess,
        Failed
    }
}
