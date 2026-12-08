using System.ComponentModel.DataAnnotations;
using SportsClubMini.Web.Validation;

namespace SportsClubMini.Web.Models.Trainers
{
    public class TrainerEditViewModel
    {
        public Guid TrainerId { get; set; }

        [Required(ErrorMessage = "Въведете име на треньора.")]
        [MaxLength(100)]
        [Display(Name = "Име")]
        public string Name { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Въведете валиден телефон.")]
        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "Въведете валиден имейл.")]
        [Display(Name = "Имейл")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Изберете клуб.")]
        [NotEmptyGuid]
        [Display(Name = "Клуб")]
        public Guid? ClubId { get; set; }

        [Required(ErrorMessage = "Изберете спорт.")]
        [NotEmptyGuid]
        [Display(Name = "Спорт")]
        public Guid? SportId { get; set; }
    }
}
