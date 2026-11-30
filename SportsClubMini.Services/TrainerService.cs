using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;

namespace SportsClubMini.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly SportsClubDbContext _db;

        public TrainerService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task Create(string name, string phone, string email, Guid clubId, Guid sportId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            var club = await _db.SportClubs
                .Include(club => club.Sports)
                .FirstOrDefaultAsync(club => club.ClubId == clubId);

            if (club is null)
            {
                throw new ArgumentException("Клубът не съществува.", nameof(clubId));
            }

            var sport = club.Sports.FirstOrDefault(sport => sport.SportId == sportId);

            if (sport is null)
            {
                throw new ArgumentException("Избраният спорт не се предлага от клуба.", nameof(sportId));
            }

            var trainer = new Trainer
            {
                TrainerId = Guid.NewGuid(),
                Name = name.Trim(),
                Phone = phone,
                Email = email,
                ClubId = clubId,
                SportId = sportId,
                Club = club,
                Sport = sport
            };

            _db.Trainers.Add(trainer);
            await _db.SaveChangesAsync();
        }

        public Task<List<Trainer>> GetAll()
        {
            return _db.Trainers
                .Include(trainer => trainer.Club)
                .Include(trainer => trainer.Sport)
                .OrderBy(trainer => trainer.Name)
                .ToListAsync();
        }
    }
}
