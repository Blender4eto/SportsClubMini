using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.SportClubs;

namespace SportsClubMini.Services
{
    public class SportClubService : ISportClubService
    {
        private readonly SportsClubDbContext _db;

        public SportClubService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task CreateAsync(SportClubCreateDto dto)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.City);
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Sport);

            var existingSport = await _db.Sports
                .FirstOrDefaultAsync(sport => sport.Name == dto.Sport.Trim());

            if (existingSport is null)
            {
                existingSport = new Sport
                {
                    SportId = Guid.NewGuid(),
                    Name = dto.Sport.Trim()
                };

                _db.Sports.Add(existingSport);
            }

            var club = new SportClub
            {
                ClubId = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                City = dto.City.Trim(),
                Address = dto.Address ?? string.Empty,
                Description = dto.Description ?? string.Empty,
                Sports = new List<Sport> { existingSport }
            };

            _db.SportClubs.Add(club);
            await _db.SaveChangesAsync();
        }

        public Task<SportClubEditDto?> GetByIdAsync(Guid id)
        {
            return _db.SportClubs
                .Where(club => club.ClubId == id)
                .Select(club => new SportClubEditDto
                {
                    Name = club.Name,
                    City = club.City,
                    Address = club.Address,
                    Description = club.Description,
                    SportIds = club.Sports.Select(sport => sport.SportId).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, SportClubEditDto dto)
        {
            var club = await _db.SportClubs.Include(club => club.Sports)
                .FirstOrDefaultAsync(club => club.ClubId == id);
            var sportIds = dto.SportIds.Distinct().ToList();
            if (club is null || sportIds.Count == 0)
            {
                return false;
            }

            var sports = await _db.Sports.Where(sport => sportIds.Contains(sport.SportId)).ToListAsync();
            if (sports.Count != sportIds.Count
                || await _db.Trainers.AnyAsync(trainer => trainer.ClubId == id && !sportIds.Contains(trainer.SportId)))
            {
                return false;
            }

            club.Name = dto.Name.Trim();
            club.City = dto.City.Trim();
            club.Address = dto.Address ?? string.Empty;
            club.Description = dto.Description ?? string.Empty;
            club.Sports.Clear();
            foreach (var sport in sports)
            {
                club.Sports.Add(sport);
            }

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var club = await _db.SportClubs.FirstOrDefaultAsync(club => club.ClubId == id);
            if (club is null || await _db.Trainers.AnyAsync(trainer => trainer.ClubId == id))
            {
                return false;
            }

            _db.SportClubs.Remove(club);
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<List<SportClubsIndexDto>> GetAll()
        {
            return _db.SportClubs
                .OrderBy(club => club.Name)
                .Select(club => new SportClubsIndexDto
                {
                    ClubId = club.ClubId,
                    Name = club.Name,
                    City = club.City,
                    Address = club.Address,
                    Description = club.Description,
                    SportNames = club.Sports
                        .OrderBy(sport => sport.Name)
                        .Select(sport => sport.Name)
                        .ToList()
                })
                .ToListAsync();
        }
    }
}
