using Microsoft.EntityFrameworkCore;
using SportsClubMini.Data;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;

namespace SportsClubMini.Services
{
    public class TrainingService : ITrainingService
    {
        private readonly SportsClubDbContext _db;

        public TrainingService(SportsClubDbContext context)
        {
            _db = context;
        }

        public async Task Create(string title, DateTime startTime, int durationMinutes, int maxParticipants, Guid trainerId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            if (durationMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Продължителността трябва да е положителна.");
            }

            if (maxParticipants <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxParticipants), "Броят участници трябва да е положителен.");
            }

            var trainer = await _db.Trainers
                .FirstOrDefaultAsync(trainer => trainer.TrainerId == trainerId);

            if (trainer is null)
            {
                throw new ArgumentException("Треньорът не съществува.", nameof(trainerId));
            }

            var training = new Training
            {
                TrainingId = Guid.NewGuid(),
                Title = title.Trim(),
                StartTime = startTime,
                DurationMinutes = durationMinutes,
                MaxParticipants = maxParticipants,
                TrainerId = trainerId,
                Trainer = trainer
            };

            _db.Trainings.Add(training);
            await _db.SaveChangesAsync();
        }

        public Task<List<Training>> GetAll()
        {
            return _db.Trainings
                .Include(training => training.Trainer)
                    .ThenInclude(trainer => trainer.Club)
                .Include(training => training.Trainer)
                    .ThenInclude(trainer => trainer.Sport)
                .OrderBy(training => training.StartTime)
                .ToListAsync();
        }
    }
}
