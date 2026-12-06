using System.ComponentModel.DataAnnotations;

namespace DogCenterAdvanced.Common;

public class NotFutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateTime date || date == default || date.Date > DateTime.Today)
        {
            return new ValidationResult("The date cannot be in the future.");
        }

        return ValidationResult.Success;
    }
}