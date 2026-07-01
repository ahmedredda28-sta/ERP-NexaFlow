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
    public class StockLowTriggerHandler : ITriggerHandler
    {
        private readonly IUnitOfWork _uow;

        public StockLowTriggerHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public TriggerType TriggerType => TriggerType.StockLow;

        public async Task<TriggerResult?> EvaluateAsync(WorkflowRule rule, CancellationToken ct)
        {
            var config = JsonSerializer.Deserialize<StockLowTriggerConfig>(rule.TriggerConfig)
                ?? new StockLowTriggerConfig(null, 0);

            IEnumerable<Product> lowStockProducts;

            if (config.ProductId.HasValue)
            {
                var product = await _uow.Products.GetByIdAsync(config.ProductId.Value, ct);
                lowStockProducts = product?.CurrentStock <= config.Threshold
                    ? new[] { product }
                    : Array.Empty<Product>();
            }
            else
            {
                var allProducts = await _uow.Products.GetAllAsync(ct);
                lowStockProducts = allProducts.Where(p =>
                    p.CurrentStock <= (config.Threshold > 0 ? config.Threshold : p.MinimumStock));
            }

            if (!lowStockProducts.Any())
                return null;

            var summary = string.Join(", ", lowStockProducts.Select(p => $"{p.Name}: {p.CurrentStock}/{p.MinimumStock}"));

            return new TriggerResult(
                Summary: $"Low stock detected: {summary}",
                Data: new Dictionary<string, object>
                {
                    ["products"] = lowStockProducts.Select(p => new { p.Name, p.CurrentStock, p.MinimumStock }).ToList()
                });
        }
    }
}
