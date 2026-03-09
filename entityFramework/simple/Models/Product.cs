using System.ComponentModel.DataAnnotations;

namespace simple.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required , StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0,double.MaxValue)]
        public decimal Price { get; set; }

        public DateTime createdAt { get; set; } = DateTime.UtcNow;

    }
}
