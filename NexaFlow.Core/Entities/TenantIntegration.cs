using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class TenantIntegration : TenantEntity
    {
        public IntegrationType Type { get; set; }
        public bool IsEnabled { get; set; }
        public string Config { get; set; } = "{}";
        public DateTime? LastTestedAt { get; set; }
        public bool? LastTestSuccess { get; set; }
    }

    public enum IntegrationType
    {
        WhatsApp,
        Gmail,
        Slack,
        GoogleSheets
    }
}
