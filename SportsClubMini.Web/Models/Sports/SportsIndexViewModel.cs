using SportsClubMini.Services.DTOs.Sports;

namespace SportsClubMini.Web.Models.Sports
{
    public class SportsIndexViewModel
    {
        public IReadOnlyList<SportsIndexDto> Sports { get; set; } = new List<SportsIndexDto>();
    }
}
