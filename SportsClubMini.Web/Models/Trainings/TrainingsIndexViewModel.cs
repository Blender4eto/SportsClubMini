using SportsClubMini.Services.DTOs.Trainings;

namespace SportsClubMini.Web.Models.Trainings
{
    public class TrainingsIndexViewModel
    {
        public IReadOnlyList<TrainingsIndexDto> Trainings { get; set; } = new List<TrainingsIndexDto>();
    }
}
