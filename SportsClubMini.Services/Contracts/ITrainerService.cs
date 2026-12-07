using SportsClubMini.Services.DTOs.Trainers;

namespace SportsClubMini.Services.Contracts
{
    public interface ITrainerService
    {
        Task<List<TrainersIndexDto>> GetAll();

        Task Create(string name, string phone, string email, Guid clubId, Guid sportId);
    }
}
