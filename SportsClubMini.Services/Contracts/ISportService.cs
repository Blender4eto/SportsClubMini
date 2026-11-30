using SportsClubMini.Data.Entities;

namespace SportsClubMini.Services.Contracts
{
    public interface ISportService
    {
        Task<List<Sport>> GetAll();

        Task Create(string name, string description);
    }
}
