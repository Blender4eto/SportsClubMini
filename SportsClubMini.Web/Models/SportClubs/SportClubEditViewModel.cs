using System.ComponentModel.DataAnnotations;

namespace SportsClubMini.Web.Models.SportClubs
{
    public class SportClubEditViewModel
    {
        public Guid ClubId { get; set; }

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

        [Required]
        [MinLength(1, ErrorMessage = "Изберете поне един спорт.")]
        [Display(Name = "Спортове")]
        public List<Guid> SportIds { get; set; } = new List<Guid>();
    }
}
