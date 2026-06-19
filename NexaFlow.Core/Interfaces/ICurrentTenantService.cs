using System;

namespace NexaFlow.Core.Interfaces
{
    public interface ICurrentTenantService
    {
        Guid TenantId { get; }
        Guid UserId { get; }
        string Role { get; }
        string? TenantName { get; }
        void SetTenant(Guid tenantId, Guid userId, string role, string? tenantName = null);
    }
}
