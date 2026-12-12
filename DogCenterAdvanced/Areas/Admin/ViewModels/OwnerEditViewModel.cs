using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Areas.Admin.ViewModels;


public class OwnerEditViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(ValidationConstants.ShortTextMaxLength)]
    public string FirstName { get; set; } = null!;

    [Required]
    [StringLength(ValidationConstants.ShortTextMaxLength)]
    public string LastName { get; set; } = null!;

    [Required]
    [StringLength(ValidationConstants.PhoneNumberMaxLength)]
    [RegularExpression(ValidationConstants.PhoneNumberPattern, ErrorMessage = "Phone number may only contain digits and +.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(ValidationConstants.LongTextMaxLength)]
    public string Email { get; set; } = null!;

    [StringLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }

    public string? IdentityUserId { get; set; }

    public IEnumerable<SelectListItem> AvailableUsers { get; set; } = new List<SelectListItem>();

    public bool IsArchived { get; set; }
}