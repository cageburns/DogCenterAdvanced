using System.ComponentModel.DataAnnotations;

namespace DogCenterAdvanced.Models.ViewModels;

public class MyAccountEditViewModel
{
    [Required]
    [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "Phone number may only contain digits and +.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
}