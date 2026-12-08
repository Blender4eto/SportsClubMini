using System.ComponentModel.DataAnnotations;

namespace SportsClubMini.Web.Models.SportClubs
{
    public class SportClubCreateViewModel
    {
        [Required(ErrorMessage = "Въведете име на клуба.")]
        [MaxLength(100)]
        [Display(Name = "Име")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете населено място.")]
        [MaxLength(100)]
        [Display(Name = "Населено място")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "Адрес")]
        public string? Address { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string? Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Въведете спорт.")]
        [MaxLength(100)]
        [Display(Name = "Спорт")]
        public string Sport { get; set; } = string.Empty;
    }
}
