using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Sports;

namespace SportsClubMini.Services
{
    public class SportService : ISportService
    {
        private readonly SportsClubDbContext _db;

        public SportService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task CreateAsync(SportCreateDto dto)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Name);

            if (await NameExistsAsync(dto.Name))
            {
                throw new InvalidOperationException("Спорт с това име вече съществува.");
            }

            var sport = new Sport
            {
                SportId = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Description = dto.Description ?? string.Empty
            };

            _db.Sports.Add(sport);
            await _db.SaveChangesAsync();
        }

        public Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
        {
            var sports = _db.Sports.Where(sport => sport.Name == name.Trim());

            if (excludeId.HasValue)
            {
                sports = sports.Where(sport => sport.SportId != excludeId.Value);
            }

            return sports.AnyAsync();
        }

        public Task<SportEditDto?> GetByIdAsync(Guid id)
        {
            return _db.Sports
                .Where(sport => sport.SportId == id)
                .Select(sport => new SportEditDto { Name = sport.Name, Description = sport.Description })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, SportEditDto dto)
        {
            var sport = await _db.Sports.FirstOrDefaultAsync(sport => sport.SportId == id);
            if (sport is null || await NameExistsAsync(dto.Name, id))
            {
                return false;
            }

            sport.Name = dto.Name.Trim();
            sport.Description = dto.Description ?? string.Empty;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var sport = await _db.Sports.FirstOrDefaultAsync(sport => sport.SportId == id);
            if (sport is null
                || await _db.Trainers.AnyAsync(trainer => trainer.SportId == id)
                || await _db.SportClubs.AnyAsync(club => club.Sports.Any(clubSport => clubSport.SportId == id)))
            {
                return false;
            }

            _db.Sports.Remove(sport);
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<List<SportsIndexDto>> GetAll()
        {
            return _db.Sports
                .OrderBy(sport => sport.Name)
                .Select(sport => new SportsIndexDto
                {
                    SportId = sport.SportId,
                    Name = sport.Name,
                    Description = sport.Description,
                    ClubsCount = _db.SportClubs.Count(club => club.Sports.Any(clubSport => clubSport.SportId == sport.SportId))
                })
                .ToListAsync();
        }
    }
}
