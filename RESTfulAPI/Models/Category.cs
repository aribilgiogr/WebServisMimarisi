using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; }
        public bool Deleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        [ForeignKey("Parent")]
        public int? ParentId { get; set; }
        public virtual Category? Parent { get; set; }

        public virtual ICollection<Product> Products { get; set; } = [];
    }
}
