using NexaFlow.Core.Entities;

namespace NexaFlow.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Tenant> Tenants { get; }
        IRepository<User> Users { get; }
        Task<int> SaveChangesAsync();
    }
}