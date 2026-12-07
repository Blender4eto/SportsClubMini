using SportsClubMini.Services.DTOs.Sports;

namespace SportsClubMini.Services.Contracts
{
    public interface ISportService
    {
        Task<List<SportsIndexDto>> GetAll();

        Task Create(string name, string description);
    }
}
