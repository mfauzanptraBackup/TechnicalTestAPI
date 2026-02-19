namespace TechnicalTestAPI.Models
{
    public class ProductImage
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public required string Url { get; set; }
        public Product? Product { get; set; }
    }
}
