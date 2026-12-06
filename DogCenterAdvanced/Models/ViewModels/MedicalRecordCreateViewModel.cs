using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.ViewModels;

public class MedicalRecordCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select the dog this record will belong to.")]
    public int DogId { get; set; }

    [ValidateNever]
    public string DogName { get; set; } = string.Empty;

    [Required]
    [StringLength(ValidationConstants.ShortTextMaxLength)]
    public string RecordType { get; set; } = string.Empty;

    [Required]
    [StringLength(ValidationConstants.StandardTextMaxLength)]
    public string Name { get; set; } = string.Empty;

    [StringLength(ValidationConstants.StandardTextMaxLength)]
    public string? Brand { get; set; }

    [DataType(DataType.Date)]
    public DateTime? NextDueDate { get; set; }

    [StringLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }
}

