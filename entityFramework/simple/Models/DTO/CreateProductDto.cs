using System.ComponentModel.DataAnnotations;    

namespace simple.Models.DTO
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

    }
}
