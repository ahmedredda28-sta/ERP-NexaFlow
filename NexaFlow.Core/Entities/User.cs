using System;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class User : TenantEntity
    {
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        public Tenant? Tenant { get; set; }
    }
}
