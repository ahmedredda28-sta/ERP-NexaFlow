using NexaFlow.Core.Entities;

namespace NexaFlow.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Tenant> Tenants { get; }
        IRepository<User> Users { get; }
        IRepository<AttendanceRecord> Attendance { get; }
        IRepository<LeaveRequest> LeaveRequests { get; }
        IRepository<Product> Products { get; }
        IRepository<StockMovement> StockMovements { get; }
        IRepository<WorkflowRule> WorkflowRules { get; }
        IRepository<WorkflowLog> WorkflowLogs { get; }
        Task<int> SaveChangesAsync();
    }
}