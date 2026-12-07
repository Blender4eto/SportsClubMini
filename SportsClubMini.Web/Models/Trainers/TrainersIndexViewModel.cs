using SportsClubMini.Services.DTOs.Trainers;

namespace SportsClubMini.Web.Models.Trainers
{
    public class TrainersIndexViewModel
    {
        public IReadOnlyList<TrainersIndexDto> Trainers { get; set; } = new List<TrainersIndexDto>();
    }
}
