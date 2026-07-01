using System;

namespace NexaFlow.Core.DTOs.Automation
{
    public record WorkflowRuleDto(
        Guid Id,
        string Name,
        string? Description,
        string TriggerType,
        string TriggerConfig,
        string ActionsConfig,
        bool IsActive,
        DateTime? LastExecutedAt,
        int TotalExecutions,
        int SuccessfulExecutions
    );

    public record CreateWorkflowRuleDto(
        string Name,
        string? Description,
        string TriggerType,
        string TriggerConfig,
        string ActionsConfig
    );

    public record WorkflowLogDto(
        Guid Id,
        string RuleName,
        DateTime ExecutedAt,
        string Status,
        string Details,
        string? TriggerData
    );
}
