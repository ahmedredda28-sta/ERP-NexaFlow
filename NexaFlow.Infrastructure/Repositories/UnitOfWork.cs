using NexaFlow.Core.Entities;
using NexaFlow.Core.Interfaces;
using NexaFlow.Infrastructure.Data;

namespace NexaFlow.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Tenants = new GenericRepository<Tenant>(_context);
            Users = new GenericRepository<User>(_context);
        }

        public IRepository<Tenant> Tenants { get; }
        public IRepository<User> Users { get; }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}