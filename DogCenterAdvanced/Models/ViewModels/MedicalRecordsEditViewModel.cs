using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.ViewModels;

public class MedicalRecordEditViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select the dog this record belongs to.")]
    public int DogId { get; set; }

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

    public bool IsArchived { get; set; }
}
