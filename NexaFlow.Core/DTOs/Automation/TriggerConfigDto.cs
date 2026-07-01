namespace NexaFlow.Core.DTOs.Automation
{
    public abstract record TriggerConfigBase;

    public record StockLowTriggerConfig(
        Guid? ProductId,
        int Threshold
    ) : TriggerConfigBase;

    public record EmployeeAbsentTriggerConfig(
        int CheckDeadlineHour,
        Guid? EmployeeId
    ) : TriggerConfigBase;

    public record ScheduledTriggerConfig(
        string CronExpression
    ) : TriggerConfigBase;
}
