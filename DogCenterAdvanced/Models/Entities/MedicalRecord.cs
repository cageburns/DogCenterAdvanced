using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.Entities;

public class MedicalRecord
{
    public int Id { get; set; }

    public int DogId { get; set; }

    [Required]
    [MaxLength(ValidationConstants.ShortTextMaxLength)]
    public string RecordType { get; set; } = null!;

    [Required]
    [MaxLength(ValidationConstants.StandardTextMaxLength)]
    public string Name { get; set; } = null!;

    public DateTime Date { get; set; }

    [MaxLength(ValidationConstants.StandardTextMaxLength)]
    public string? Brand { get; set; }

    public DateTime? NextDueDate { get; set; }

    [MaxLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }

    public Dog Dog { get; set; } = null!;

    public bool IsArchived { get; set; } = false;
}