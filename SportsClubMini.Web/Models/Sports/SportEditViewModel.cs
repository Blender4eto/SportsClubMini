using System.ComponentModel.DataAnnotations;

namespace SportsClubMini.Web.Models.Sports
{
    public class SportEditViewModel
    {
        public Guid SportId { get; set; }

        [Required(ErrorMessage = "Въведете име на спорта.")]
        [MaxLength(100)]
        [Display(Name = "Име")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string? Description { get; set; } = string.Empty;
    }
}
