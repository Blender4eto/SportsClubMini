using SportsClubMini.Services.DTOs.Trainers;

namespace SportsClubMini.Services.Contracts
{
    public interface ITrainerService
    {
        Task<List<TrainersIndexDto>> GetAll();

        Task CreateAsync(TrainerCreateDto dto);

        Task<TrainerEditDto?> GetByIdAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, TrainerEditDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}
