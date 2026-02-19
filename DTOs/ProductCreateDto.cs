using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TechnicalTestAPI.DTOs
{
    public class ProductCreateDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public decimal Price { get; set; }
        public string? Description { get; set; }
        [Required]
        public string Category { get; set; }
        [Required]
        [MinLength(1)]
        public List<string> Images { get; set; }
    }
}
