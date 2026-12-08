using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Trainings;

namespace SportsClubMini.Services
{
    public class TrainingService : ITrainingService
    {
        private readonly SportsClubDbContext _db;

        public TrainingService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task CreateAsync(TrainingCreateDto dto)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(dto.Title);

            if (dto.DurationMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dto.DurationMinutes), "Продължителността трябва да е положителна.");
            }

            if (dto.MaxParticipants <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dto.MaxParticipants), "Броят участници трябва да е положителен.");
            }

            var trainer = await _db.Trainers
                .FirstOrDefaultAsync(trainer => trainer.TrainerId == dto.TrainerId);

            if (trainer is null)
            {
                throw new ArgumentException("Треньорът не съществува.", nameof(dto.TrainerId));
            }

            var training = new Training
            {
                TrainingId = Guid.NewGuid(),
                Title = dto.Title.Trim(),
                StartTime = dto.StartTime,
                DurationMinutes = dto.DurationMinutes,
                MaxParticipants = dto.MaxParticipants,
                TrainerId = dto.TrainerId,
                Trainer = trainer
            };

            _db.Trainings.Add(training);
            await _db.SaveChangesAsync();
        }

        public Task<TrainingEditDto?> GetByIdAsync(Guid id)
        {
            return _db.Trainings
                .Where(training => training.TrainingId == id)
                .Select(training => new TrainingEditDto
                {
                    Title = training.Title,
                    StartTime = training.StartTime,
                    DurationMinutes = training.DurationMinutes,
                    MaxParticipants = training.MaxParticipants,
                    TrainerId = training.TrainerId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, TrainingEditDto dto)
        {
            var training = await _db.Trainings.FirstOrDefaultAsync(training => training.TrainingId == id);
            if (training is null || dto.DurationMinutes <= 0 || dto.MaxParticipants <= 0
                || !await _db.Trainers.AnyAsync(trainer => trainer.TrainerId == dto.TrainerId))
            {
                return false;
            }

            training.Title = dto.Title.Trim();
            training.StartTime = dto.StartTime;
            training.DurationMinutes = dto.DurationMinutes;
            training.MaxParticipants = dto.MaxParticipants;
            training.TrainerId = dto.TrainerId;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var training = await _db.Trainings.FirstOrDefaultAsync(training => training.TrainingId == id);
            if (training is null)
            {
                return false;
            }

            _db.Trainings.Remove(training);
            await _db.SaveChangesAsync();
            return true;
        }

        public Task<List<TrainingsIndexDto>> GetAll()
        {
            return _db.Trainings
                .OrderBy(training => training.StartTime)
                .Select(training => new TrainingsIndexDto
                {
                    TrainingId = training.TrainingId,
                    Title = training.Title,
                    StartTime = training.StartTime,
                    DurationMinutes = training.DurationMinutes,
                    MaxParticipants = training.MaxParticipants,
                    TrainerName = training.Trainer.Name,
                    ClubName = training.Trainer.Club.Name,
                    SportName = training.Trainer.Sport.Name
                })
                .ToListAsync();
        }
    }
}
