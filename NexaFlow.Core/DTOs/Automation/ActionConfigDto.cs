namespace NexaFlow.Core.DTOs.Automation
{
    public abstract record ActionConfigBase(string Type);

    public record SendEmailAction(
        string To,
        string Subject,
        string Body
    ) : ActionConfigBase("SendEmail");

    public record SendWhatsAppAction(
        string To,
        string Message
    ) : ActionConfigBase("SendWhatsApp");

    public record SendSlackAction(
        string Message,
        string? Channel
    ) : ActionConfigBase("SendSlack");

    public record CreateActivityAction(
        string Subject,
        string ActivityType,
        Guid? AssignToUserId
    ) : ActionConfigBase("CreateActivity");
}
