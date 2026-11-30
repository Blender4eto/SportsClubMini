using SportsClubMini.Data.Entities;

namespace SportsClubMini.Services.Contracts
{
    public interface ITrainerService
    {
        Task<List<Trainer>> GetAll();

        Task Create(string name, string phone, string email, Guid clubId, Guid sportId);
    }
}
