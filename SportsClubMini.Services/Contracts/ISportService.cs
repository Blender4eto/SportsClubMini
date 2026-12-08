using SportsClubMini.Services.DTOs.Sports;

namespace SportsClubMini.Services.Contracts
{
    public interface ISportService
    {
        Task<List<SportsIndexDto>> GetAll();

        Task CreateAsync(SportCreateDto dto);

        Task<SportEditDto?> GetByIdAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, SportEditDto dto);

        Task<bool> DeleteAsync(Guid id);

        Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
    }
}
