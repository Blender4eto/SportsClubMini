using SportsClubMini.Services.DTOs.Trainings;

namespace SportsClubMini.Services.Contracts
{
    public interface ITrainingService
    {
        Task<List<TrainingsIndexDto>> GetAll();

        Task Create(string title, DateTime startTime, int durationMinutes, int maxParticipants, Guid trainerId);
    }
}
