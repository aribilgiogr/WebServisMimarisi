namespace RESTfulAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? SKU { get; set; }
        public string? Barcode { get; set; }

        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
