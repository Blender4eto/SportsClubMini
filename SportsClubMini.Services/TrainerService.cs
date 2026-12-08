using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Trainers;

namespace SportsClubMini.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly SportsClubDbContext _db;

        public TrainerService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task CreateAsync(TrainerCreateDto dto)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Name);

            var club = await _db.SportClubs
                .Include(club => club.Sports)
                .FirstOrDefaultAsync(club => club.ClubId == dto.ClubId);

            if (club is null)
            {
                throw new ArgumentException("Клубът не съществува.", nameof(dto.ClubId));
            }

            var sport = club.Sports.FirstOrDefault(sport => sport.SportId == dto.SportId);

            if (sport is null)
            {
                throw new ArgumentException("Избраният спорт не се предлага от клуба.", nameof(dto.SportId));
            }

            var trainer = new Trainer
            {
                TrainerId = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Phone = dto.Phone ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                ClubId = dto.ClubId,
                SportId = dto.SportId,
                Club = club,
                Sport = sport
            };

            _db.Trainers.Add(trainer);
            await _db.SaveChangesAsync();
        }

        public Task<TrainerEditDto?> GetByIdAsync(Guid id)
        {
            return _db.Trainers
                .Where(trainer => trainer.TrainerId == id)
                .Select(trainer => new TrainerEditDto
                {
                    Name = trainer.Name,
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                    ClubId = trainer.ClubId,
                    SportId = trainer.SportId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, TrainerEditDto dto)
        {
            var trainer = await _db.Trainers.FirstOrDefaultAsync(trainer => trainer.TrainerId == id);
            if (trainer is null || !await _db.SportClubs.AnyAsync(club => club.ClubId == dto.ClubId
                && club.Sports.Any(sport => sport.SportId == dto.SportId)))
            {
                return false;
            }

            trainer.Name = dto.Name.Trim();
            trainer.Phone = dto.Phone ?? string.Empty;
            trainer.Email = dto.Email ?? string.Empty;
            trainer.ClubId = dto.ClubId;
            trainer.SportId = dto.SportId;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var trainer = await _db.Trainers.FirstOrDefaultAsync(trainer => trainer.TrainerId == id);
            if (trainer is null || await _db.Trainings.AnyAsync(training => training.TrainerId == id))
            {
                return false;
            }

            _db.Trainers.Remove(trainer);
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<List<TrainersIndexDto>> GetAll()
        {
            return _db.Trainers
                .OrderBy(trainer => trainer.Name)
                .Select(trainer => new TrainersIndexDto
                {
                    TrainerId = trainer.TrainerId,
                    Name = trainer.Name,
                    Phone = trainer.Phone,
                    Email = trainer.Email,
                    ClubName = trainer.Club.Name,
                    SportName = trainer.Sport.Name
                })
                .ToListAsync();
        }
    }
}
