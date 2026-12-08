using System.ComponentModel.DataAnnotations;
using SportsClubMini.Web.Validation;

namespace SportsClubMini.Web.Models.Trainings
{
    public class TrainingEditViewModel
    {
        public Guid TrainingId { get; set; }

        [Required(ErrorMessage = "Въведете заглавие.")]
        [MaxLength(150)]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете дата и час.")]
        [Display(Name = "Дата и час")]
        public DateTime? StartTime { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Продължителността трябва да е положителна.")]
        [Display(Name = "Продължителност в минути")]
        public int DurationMinutes { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Броят участници трябва да е положителен.")]
        [Display(Name = "Максимален брой участници")]
        public int MaxParticipants { get; set; }

        [Required(ErrorMessage = "Изберете треньор.")]
        [NotEmptyGuid]
        [Display(Name = "Треньор")]
        public Guid? TrainerId { get; set; }
    }
}
