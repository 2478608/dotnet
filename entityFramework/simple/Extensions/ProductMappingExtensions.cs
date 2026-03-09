using simple.Models;
using simple.Models.DTO;

namespace simple.Extensions
{
    public static class ProductMappingExtensions
    {
        public static ProductDto ToDto(this Product p)
        {
            return new ProductDto
            {
                ID = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CreatedAt = p.createdAt
            };
        }

        public static Product ToModel(this CreateProductDto dto)
        {
            return new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price
            };
        }

        public static void UpdateModel(this Product p,UpdateProductDto dto)
        {
            p.Name = dto.Name;
            p.Description = dto.Description;    
            p.Price = dto.Price;
        }
    }
}
