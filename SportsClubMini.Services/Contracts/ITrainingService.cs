using SportsClubMini.Services.DTOs.Trainings;

namespace SportsClubMini.Services.Contracts
{
    public interface ITrainingService
    {
        Task<List<TrainingsIndexDto>> GetAll();

        Task CreateAsync(TrainingCreateDto dto);

        Task<TrainingEditDto?> GetByIdAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, TrainingEditDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}
