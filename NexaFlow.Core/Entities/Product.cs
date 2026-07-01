using System.Collections.Generic;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class Product : TenantEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? SKU { get; set; }
        public string? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int CurrentStock { get; set; }
        public int MinimumStock { get; set; }
        public bool IsLowStock { get; set; }
        public string? Description { get; set; }
        public ICollection<StockMovement> Movements { get; set; } = new List<StockMovement>();
    }
}