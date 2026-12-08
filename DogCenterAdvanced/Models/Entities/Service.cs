using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.Entities;

public class Service
{
    public int Id { get; set; }

    [Required]
    [MaxLength(ValidationConstants.StandardTextMaxLength)]
    public string ServiceName { get; set; } = null!;

    [Required]
    [MaxLength(ValidationConstants.ShortTextMaxLength)]
    public string ServiceType { get; set; } = null!;

    [Range(typeof(decimal), ValidationConstants.MinimumServicePrice, ValidationConstants.MaximumServicePrice)]
    public decimal Price { get; set; }

    [Range(ValidationConstants.MinimumServiceDuration, ValidationConstants.MaximumServiceDuration)]
    public int? DurationMinutes { get; set; }

    [Range(ValidationConstants.MinimumSessionCapacity, ValidationConstants.MaximumSessionCapacity)]
    public int? Capacity { get; set; }

    [Required]
    [MaxLength(ValidationConstants.LongTextMaxLength)]
    public string Description { get; set; } = null!;

    public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    public bool IsArchived { get; set; } = false;
}