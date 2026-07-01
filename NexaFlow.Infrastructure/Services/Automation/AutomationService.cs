using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using NexaFlow.Core.Entities;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Services.Automation
{
    public class AutomationService : IAutomationService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEnumerable<ITriggerHandler> _triggerHandlers;
        private readonly IEnumerable<IActionHandler> _actionHandlers;
        private readonly ILogger<AutomationService> _logger;

        public AutomationService(
            IUnitOfWork uow,
            IEnumerable<ITriggerHandler> triggerHandlers,
            IEnumerable<IActionHandler> actionHandlers,
            ILogger<AutomationService> logger)
        {
            _uow = uow;
            _triggerHandlers = triggerHandlers;
            _actionHandlers = actionHandlers;
            _logger = logger;
        }

        public async Task EvaluateAllRulesAsync(Guid tenantId, CancellationToken ct)
        {
            var rules = await _uow.WorkflowRules.FindAsync(r => r.IsActive && r.TenantId == tenantId, ct);

            foreach (var rule in rules)
            {
                await EvaluateRuleAsync(rule, tenantId, ct);
            }
        }

        public async Task EvaluateRuleAsync(WorkflowRule rule, Guid tenantId, CancellationToken ct)
        {
            try
            {
                var triggerHandler = _triggerHandlers.FirstOrDefault(h => h.TriggerType == rule.TriggerType);

                if (triggerHandler == null)
                {
                    _logger.LogWarning("No handler for trigger type {TriggerType}", rule.TriggerType);
                    return;
                }

                var triggerResult = await triggerHandler.EvaluateAsync(rule, ct);

                if (triggerResult == null)
                {
                    return;
                }

                var actions = JsonSerializer.Deserialize<List<JsonElement>>(rule.ActionsConfig) ?? new List<JsonElement>();
                var actionResults = new List<string>();

                foreach (var actionElement in actions)
                {
                    var actionType = actionElement.GetProperty("type").GetString() ?? string.Empty;
                    var actionHandler = _actionHandlers.FirstOrDefault(h => h.ActionType == actionType);

                    if (actionHandler == null)
                    {
                        actionResults.Add($"⚠ Unknown action type: {actionType}");
                        continue;
                    }

                    var result = await actionHandler.ExecuteAsync(actionElement.GetRawText(), triggerResult, tenantId, ct);
                    actionResults.Add(result.Success ? $"✓ {result.Message}" : $"✗ {result.Message}");
                }

                var hasFailures = actionResults.Any(r => r.StartsWith("✗"));
                var log = new WorkflowLog
                {
                    TenantId = tenantId,
                    RuleId = rule.Id,
                    ExecutedAt = DateTime.UtcNow,
                    Status = hasFailures
                        ? (actionResults.All(r => r.StartsWith("✗")) ? WorkflowLogStatus.Failed : WorkflowLogStatus.PartialSuccess)
                        : WorkflowLogStatus.Success,
                    Details = string.Join("\n", actionResults),
                    TriggerData = triggerResult.Summary
                };

                _uow.WorkflowLogs.Add(log);
                rule.LastExecutedAt = DateTime.UtcNow;
                await _uow.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error evaluating rule '{RuleName}'", rule.Name);
            }
        }
    }
}
