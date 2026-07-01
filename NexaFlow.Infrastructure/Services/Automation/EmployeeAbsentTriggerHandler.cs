using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NexaFlow.Core.DTOs.Automation;
using NexaFlow.Core.Entities;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class EmployeeAbsentTriggerHandler : ITriggerHandler
    {
        private readonly IUnitOfWork _uow;

        public EmployeeAbsentTriggerHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public TriggerType TriggerType => TriggerType.EmployeeAbsent;

        public async Task<TriggerResult?> EvaluateAsync(WorkflowRule rule, CancellationToken ct)
        {
            var config = JsonSerializer.Deserialize<EmployeeAbsentTriggerConfig>(rule.TriggerConfig)
                ?? new EmployeeAbsentTriggerConfig(10, null);

            var currentHour = DateTime.UtcNow.AddHours(3).Hour;

            if (currentHour < config.CheckDeadlineHour)
                return null;

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var attendanceToday = await _uow.Attendance.FindAsync(a => a.Date == today, ct);
            var presentEmployeeIds = attendanceToday.Select(a => a.EmployeeId).ToHashSet();

            var allEmployees = await _uow.Users.GetAllAsync(ct);
            var absentEmployees = allEmployees
                .Where(e => e.Role == UserRoles.Employee && !presentEmployeeIds.Contains(e.Id))
                .ToList();

            if (!absentEmployees.Any())
                return null;

            return new TriggerResult(
                Summary: $"{absentEmployees.Count} employee(s) absent today",
                Data: new Dictionary<string, object>
                {
                    ["absentCount"] = absentEmployees.Count,
                    ["employees"] = absentEmployees.Select(e => e.FirstName + " " + e.LastName).ToList()
                });
        }
    }
}
