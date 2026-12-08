using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.Entities;

public class Dog
{
    public int Id { get; set; }

    [StringLength(ValidationConstants.ShortTextMaxLength)]
    public string Name { get; set; } = null!;

    [StringLength(ValidationConstants.ShortTextMaxLength)]  
    public string Breed { get; set; } = null!;

    public DateTime Birthday { get; set; }

    [Required]
    [MaxLength(15)]
    public string MicrochipId { get; set; } = null!;

    public int OwnerId { get; set; }

    public DateTime RegistrationDate { get; set; }

    public bool IsVip { get; set; }

    [StringLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }

    public Owner Owner { get; set; } = null!;

    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    public ICollection<DogSchedule> DogSchedules { get; set; } = new List<DogSchedule>();

    public bool IsArchived { get; set; } = false;
}