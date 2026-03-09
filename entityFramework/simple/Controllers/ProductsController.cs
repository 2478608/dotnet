using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using simple.Data;
using simple.Models;
using simple.Models.DTO;
using simple.Extensions;

namespace simple.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        //get api/product
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            var prod = await _db.Products
                .OrderByDescending(p => p.Id)
                .Select(p => p.ToDto())
                .ToListAsync();

            return Ok(prod);
        }


        //get api.product{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> Get(int id)
        {
            var prod = await _db.Products.FindAsync(id);
            return prod == null ? NotFound() : Ok(prod.ToDto());
        }

        //post api/product
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        {
            var prod = dto.ToModel();

            _db.Products.Add(prod);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = prod.Id }, prod.ToDto());
        }


        // PUT api/products/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Id mismatch");

            var prod = await _db.Products.FindAsync(id);
            if (prod == null) return NotFound();

            prod.UpdateModel(dto);
            await _db.SaveChangesAsync();

            return NoContent();
        }


        // DELETE api/products/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
