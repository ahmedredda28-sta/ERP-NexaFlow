using System;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class LeaveRequest : TenantEntity
    {
        public Guid EmployeeId { get; set; }
        public User Employee { get; set; } = null!;
        public LeaveType Type { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string? ReviewNote { get; set; }
        public Guid? ReviewedById { get; set; }
        public User? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public int TotalDays => (EndDate.DayNumber - StartDate.DayNumber) + 1;
    }

    public enum LeaveType
    {
        Annual,
        Sick,
        Emergency,
        Unpaid
    }

    public enum LeaveStatus
    {
        Pending,
        Approved,
        Rejected
    }
}