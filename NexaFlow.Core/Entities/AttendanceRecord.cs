using System;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class AttendanceRecord : TenantEntity
    {
        public Guid EmployeeId { get; set; }
        public User Employee { get; set; } = null!;
        public DateOnly Date { get; set; }
        public TimeOnly? CheckIn { get; set; }
        public TimeOnly? CheckOut { get; set; }
        public AttendanceStatus Status { get; set; }

        public TimeSpan? WorkingHours =>
            (CheckIn.HasValue && CheckOut.HasValue)
                ? CheckOut.Value - CheckIn.Value
                : null;
    }

    public enum AttendanceStatus
    {
        Present,
        Absent,
        OnLeave,
        Late
    }
}