using System;

namespace NexaFlow.Core.DTOs.HR
{
    public class CheckInDto
    {
        public Guid EmployeeId { get; set; }
    }

    public class CheckOutDto
    {
        public Guid AttendanceRecordId { get; set; }
    }

    public class AttendanceDto
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public TimeOnly? CheckIn { get; set; }
        public TimeOnly? CheckOut { get; set; }
        public string Status { get; set; } = string.Empty;
        public TimeSpan? WorkingHours { get; set; }
    }

    public class AttendanceSummaryDto
    {
        public DateOnly Date { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public int Late { get; set; }
        public int OnLeave { get; set; }
    }
}
