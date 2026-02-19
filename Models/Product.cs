using System;
using System.Collections.Generic;

namespace TechnicalTestAPI.Models
{
    public class Product
    {
        public long Id { get; set; }
        public required string Title { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public required string Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public long CreatedById { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long? UpdatedById { get; set; }
        public List<ProductImage> Images { get; set; } = new();
    }
}
