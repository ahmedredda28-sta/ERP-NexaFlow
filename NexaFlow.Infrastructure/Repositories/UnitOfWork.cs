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
            Attendance = new GenericRepository<AttendanceRecord>(_context);
            LeaveRequests = new GenericRepository<LeaveRequest>(_context);
            Products = new GenericRepository<Product>(_context);
            StockMovements = new GenericRepository<StockMovement>(_context);
            WorkflowRules = new GenericRepository<WorkflowRule>(_context);
            WorkflowLogs = new GenericRepository<WorkflowLog>(_context);
        }

        public IRepository<Tenant> Tenants { get; }
        public IRepository<User> Users { get; }
        public IRepository<AttendanceRecord> Attendance { get; }
        public IRepository<LeaveRequest> LeaveRequests { get; }
        public IRepository<Product> Products { get; }
        public IRepository<StockMovement> StockMovements { get; }
        public IRepository<WorkflowRule> WorkflowRules { get; }
        public IRepository<WorkflowLog> WorkflowLogs { get; }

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