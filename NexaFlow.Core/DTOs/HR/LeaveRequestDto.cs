using System;

namespace NexaFlow.Core.DTOs.HR
{
    public class CreateLeaveRequestDto
    {
        public string Type { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class ReviewLeaveDto
    {
        public bool Approved { get; set; }
        public string? ReviewNote { get; set; }
    }

    public class LeaveRequestDto
    {
        public Guid Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int TotalDays { get; set; }
        public string? ReviewNote { get; set; }
        public string? ReviewedByName { get; set; }
    }
}
