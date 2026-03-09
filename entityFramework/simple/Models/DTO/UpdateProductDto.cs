using System.ComponentModel.DataAnnotations;

namespace simple.Models.DTO
{
    public class UpdateProductDto
    {
        [Required]
        public int Id { get; set; }

        [Required , StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
