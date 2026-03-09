using Microsoft.EntityFrameworkCore;
using entityFramework.Models;

namespace entityFramework.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {            
        }

        public DbSet<Country> Countries { get; set; }
        public DbSet<Person> Persons { get; set; } 
    }
}
