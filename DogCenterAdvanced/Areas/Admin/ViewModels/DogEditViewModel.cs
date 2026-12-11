using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DogCenterAdvanced.Areas.Admin.ViewModels;

public class DogEditViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(ValidationConstants.ShortTextMaxLength)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(ValidationConstants.ShortTextMaxLength)]
    public string Breed { get; set; } = null!;

    [Required]
    [NotFutureDate]
    [DataType(DataType.Date)]
    public DateTime Birthday { get; set; }

    [Required]
    [RegularExpression(ValidationConstants.MicrochipIdPattern, ErrorMessage = "Microchip ID must contain exactly 15 digits.")]
    public string MicrochipId { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int OwnerId { get; set; }

    [ValidateNever]
    public IEnumerable<OwnerListViewModel> Owners { get; set; } = new List<OwnerListViewModel>();

    public bool IsVip { get; set; }

    [StringLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }

    public bool IsArchived { get; set; }
}