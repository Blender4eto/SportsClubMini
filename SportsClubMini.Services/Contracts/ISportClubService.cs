using SportsClubMini.Services.DTOs.SportClubs;

namespace SportsClubMini.Services.Contracts
{
    public interface ISportClubService
    {
        Task<List<SportClubsIndexDto>> GetAll();

        Task Create(string name, string sport, string city, string address, string description);
    }
}
