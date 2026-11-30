using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;

namespace SportsClubMini.Services
{
    public class SportService : ISportService
    {
        private readonly SportsClubDbContext _db;

        public SportService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task Create(string name, string description)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            name = name.Trim();

            if (await _db.Sports.AnyAsync(sport => sport.Name == name))
            {
                throw new InvalidOperationException("Спорт с това име вече съществува.");
            }

            var sport = new Sport
            {
                SportId = Guid.NewGuid(),
                Name = name,
                Description = description
            };

            _db.Sports.Add(sport);
            await _db.SaveChangesAsync();
        }

        public Task<List<Sport>> GetAll()
        {
            return _db.Sports
                .OrderBy(sport => sport.Name)
                .ToListAsync();
        }
    }
}
