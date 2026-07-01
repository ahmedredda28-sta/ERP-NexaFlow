using System;
using System.Collections.Generic;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class WorkflowRule : TenantEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TriggerType TriggerType { get; set; }
        public string TriggerConfig { get; set; } = "{}";
        public string ActionsConfig { get; set; } = "[]";
        public bool IsActive { get; set; } = true;
        public DateTime? LastExecutedAt { get; set; }

        public ICollection<WorkflowLog> Logs { get; set; } = new List<WorkflowLog>();
    }

    public enum TriggerType
    {
        StockLow,
        EmployeeAbsent,
        LeaveRequestPending,
        ScheduledDaily,
        ScheduledWeekly
    }
}
