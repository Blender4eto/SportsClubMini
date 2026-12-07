using SportsClubMini.Services.DTOs.SportClubs;

namespace SportsClubMini.Web.Models.SportClubs
{
    public class SportClubsIndexViewModel
    {
        public IReadOnlyList<SportClubsIndexDto> Clubs { get; set; } = new List<SportClubsIndexDto>();
    }
}
