using System;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services
{
    public class CurrentTenantService : ICurrentTenantService
    {
        public Guid TenantId { get; private set; } = Guid.Empty;
        public Guid UserId { get; private set; } = Guid.Empty;
        public string Role { get; private set; } = string.Empty;
        public string? TenantName { get; private set; }

        public void SetTenant(Guid tenantId, Guid userId, string role, string? tenantName = null)
        {
            TenantId = tenantId;
            UserId = userId;
            Role = role;
            TenantName = tenantName;
        }
    }
}
