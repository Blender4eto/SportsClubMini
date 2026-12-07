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

        public async Task Create(string name, string sport, string city, string address, string description)
        {
            var existingSport = await _db.Sports
                .FirstOrDefaultAsync(s => s.Name == sport);

            if (existingSport is null)
            {
                existingSport = new Sport
                {
                    SportId = Guid.NewGuid(),
                    Name = sport
                };

                _db.Sports.Add(existingSport);
            }

            var club = new SportClub
            {
                ClubId = Guid.NewGuid(),
                Name = name,
                City = city,
                Address = address,
                Description = description,
                Sports = new List<Sport> { existingSport }
            };

            _db.SportClubs.Add(club);
            await _db.SaveChangesAsync();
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
