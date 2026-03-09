using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using entityFramework.Models;
using entityFramework.Data;

namespace entityFramework.Seed
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services, CancellationToken ct = default)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var env = scope.ServiceProvider.GetRequiredService<IHostEnvironment>();

            // Ensure DB + apply migrations
            await context.Database.MigrateAsync(ct);

            var seedFolder = Path.Combine(env.ContentRootPath, "Seed");
            var countriesPath = Path.Combine(seedFolder, "countries.json");
            var personsPath = Path.Combine(seedFolder, "persons.json");

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Seed Countries first
            if (File.Exists(countriesPath) && !await context.Countries.AnyAsync(ct))
            {
                var countriesJson = await File.ReadAllTextAsync(countriesPath, ct);
                var countries = JsonSerializer.Deserialize<List<Country>>(countriesJson, jsonOptions) ?? new();

                if (countries.Count > 0)
                {
                    context.Countries.AddRange(countries);
                    await context.SaveChangesAsync(ct);
                }
            }

            // Seed Persons next
            if (File.Exists(personsPath) && !await context.Persons.AnyAsync(ct))
            {
                var personsJson = await File.ReadAllTextAsync(personsPath, ct);
                var persons = JsonSerializer.Deserialize<List<Person>>(personsJson, jsonOptions) ?? new();

                // Optional: filter out persons with non-existing CountryID
                var existingCountryIds = await context.Countries.Select(c => c.CountryID).ToListAsync(ct);
                var validPersons = persons.Where(p => existingCountryIds.Contains(p.CountryID)).ToList();

                if (validPersons.Count > 0)
                {
                    // Ensure PersonID present; if empty Guid, assign one
                    foreach (var p in validPersons)
                    {
                        if (p.PersonID == Guid.Empty)
                            p.PersonID = Guid.NewGuid();
                    }

                    context.Persons.AddRange(validPersons);
                    await context.SaveChangesAsync(ct);
                }
            }
        }
    }
}
