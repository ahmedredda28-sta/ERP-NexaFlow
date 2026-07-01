using System;

namespace NexaFlow.Core.DTOs.Inventory
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? SKU { get; set; }
        public string? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int MinimumStock { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int MinimumStock { get; set; }
        public string? Description { get; set; }
    }

    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? SKU { get; set; }
        public string? Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int CurrentStock { get; set; }
        public int MinimumStock { get; set; }
        public bool IsLowStock { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
