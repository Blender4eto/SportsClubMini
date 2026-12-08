using SportsClubMini.Services.DTOs.SportClubs;

namespace SportsClubMini.Services.Contracts
{
    public interface ISportClubService
    {
        Task<List<SportClubsIndexDto>> GetAll();

        Task CreateAsync(SportClubCreateDto dto);

        Task<SportClubEditDto?> GetByIdAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, SportClubEditDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}
