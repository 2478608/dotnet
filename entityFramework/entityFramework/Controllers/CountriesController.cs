using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using entityFramework.Models;
using entityFramework.Data;

namespace entityFramework.Controllers
{
     
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CountriesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: api/countries
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Country>>> GetAll(CancellationToken ct)
        {
            var items = await _db.Countries.AsNoTracking().ToListAsync(ct);
            return Ok(items);
        }

        // GET: api/countries/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Country>> GetById(Guid id, CancellationToken ct)
        {
            var item = await _db.Countries.FindAsync(new object[] { id }, ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST: api/countries
        [HttpPost]
        public async Task<ActionResult<Country>> Create([FromBody] Country country, CancellationToken ct)
        {
            if (country.CountryId == Guid.Empty)
                country.CountryId = Guid.NewGuid();

            _db.Countries.Add(country);
            await _db.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { id = country.CountryId }, country);
        }

        // PUT: api/countries/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Country update, CancellationToken ct)
        {
            if (id != update.CountryId) return BadRequest("ID mismatch.");

            var existing = await _db.Countries.FindAsync(new object[] { id }, ct);
            if (existing == null) return NotFound();

            existing.CountryName = update.CountryName;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // DELETE: api/countries/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var existing = await _db.Countries.FindAsync(new object[] { id }, ct);
            if (existing == null) return NotFound();

            _db.Countries.Remove(existing);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}