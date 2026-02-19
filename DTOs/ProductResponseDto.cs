using System.Collections.Generic;
using System;

namespace TechnicalTestAPI.DTOs
{
    public class ProductResponseDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string Category { get; set; }
        public List<string> Images { get; set; }

        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public long CreatedById { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public long? UpdatedById { get; set; }
    }
}
