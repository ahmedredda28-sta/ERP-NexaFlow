using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Jobs
{
    public class AutomationJob
    {
        private readonly IAutomationService _automationService;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<AutomationJob> _logger;

        public AutomationJob(IAutomationService automationService, IUnitOfWork uow, ILogger<AutomationJob> logger)
        {
            _automationService = automationService;
            _uow = uow;
            _logger = logger;
        }

        public async Task RunForAllTenantsAsync(CancellationToken ct)
        {
            _logger.LogInformation("Automation job started at {Time}", DateTime.UtcNow);

            var tenants = await _uow.Tenants.FindAsync(t => t.IsActive, ct);

            foreach (var tenant in tenants)
            {
                try
                {
                    await _automationService.EvaluateAllRulesAsync(tenant.Id, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Automation failed for tenant {TenantId}", tenant.Id);
                }
            }

            _logger.LogInformation("Automation job completed at {Time}", DateTime.UtcNow);
        }
    }
}
