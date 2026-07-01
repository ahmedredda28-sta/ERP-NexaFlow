using System;
using NexaFlow.Core.Entities.Base;

namespace NexaFlow.Core.Entities
{
    public class StockMovement : TenantEntity
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public StockMovementType Type { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
        public Guid CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;
    }

    public enum StockMovementType
    {
        In,
        Out
    }
}