using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using entityFramework.Data;
using entityFramework.Models;


namespace entityFramework.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PersonsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: api/persons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Person>>> GetAll(CancellationToken ct)
        {
            var items = await _db.Persons
                .AsNoTracking()
                .ToListAsync(ct);

            return Ok(items);
        }

        // GET: api/persons/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Person>> GetById(Guid id, CancellationToken ct)
        {
            var item = await _db.Persons.FindAsync(new object[] { id }, ct);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // POST: api/persons
        [HttpPost]
        public async Task<ActionResult<Person>> Create([FromBody] Person person, CancellationToken ct)
        {
            if (person.PersonId == Guid.Empty)
                person.PersonId = Guid.NewGuid();

            // Optional: ensure related Country exists
            var countryExists = await _db.Countries.AnyAsync(c => c.CountryId == person.CountryId, ct);
            if (!countryExists)
                return BadRequest("Invalid CountryID.");

            _db.Persons.Add(person);
            await _db.SaveChangesAsync(ct);

            return CreatedAtAction(nameof(GetById), new { id = person.PersonId }, person);
        }

        // PUT: api/persons/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Person update, CancellationToken ct)
        {
            if (id != update.PersonId) return BadRequest("ID mismatch.");

            var existing = await _db.Persons.FindAsync(new object[] { id }, ct);
            if (existing == null) return NotFound();

            // Optional: validate CountryID if changed
            if (existing.CountryId != update.CountryId)
            {
                var countryExists = await _db.Countries.AnyAsync(c => c.CountryId == update.CountryId, ct);
                if (!countryExists) return BadRequest("Invalid CountryID.");
            }

            // Update fields
            existing.PersonName = update.PersonName;
            existing.Email = update.Email;
            existing.DateOfBirth = update.DateOfBirth;
            existing.Gender = update.Gender;
            existing.CountryId = update.CountryId;
            existing.Address = update.Address;
            existing.ReceiveNewsLetters = update.ReceiveNewsLetters;

            await _db.SaveChangesAsync(ct);
            return NoContent();
        }

        // DELETE: api/persons/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var existing = await _db.Persons.FindAsync(new object[] { id }, ct);
            if (existing == null) return NotFound();

            _db.Persons.Remove(existing);
            await _db.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}