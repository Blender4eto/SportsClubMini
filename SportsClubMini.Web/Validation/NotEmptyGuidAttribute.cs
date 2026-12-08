using System.ComponentModel.DataAnnotations;

namespace SportsClubMini.Web.Validation
{
    public class NotEmptyGuidAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null || value is Guid id && id != Guid.Empty)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult($"Изберете валидна стойност за {validationContext.DisplayName}.");
        }
    }
}
