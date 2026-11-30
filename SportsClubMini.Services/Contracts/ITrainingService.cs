using SportsClubMini.Data.Entities;

namespace SportsClubMini.Services.Contracts
{
    public interface ITrainingService
    {
        Task<List<Training>> GetAll();

        Task Create(string title, DateTime startTime, int durationMinutes, int maxParticipants, Guid trainerId);
    }
}
