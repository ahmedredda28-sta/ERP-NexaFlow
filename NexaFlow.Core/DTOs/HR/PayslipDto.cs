using System;

namespace NexaFlow.Core.DTOs.HR
{
    public class PayslipDto
    {
        public Guid EmployeeId { get; set; }
        public string EmployeeFullName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateOnly Month { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal GrossSalary { get; set; }
        public int WorkingDays { get; set; }
        public int AbsentDays { get; set; }
        public int LeaveDays { get; set; }
        public int PresentDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal AbsenceDeduction { get; set; }
        public decimal NetSalary { get; set; }
    }
}
