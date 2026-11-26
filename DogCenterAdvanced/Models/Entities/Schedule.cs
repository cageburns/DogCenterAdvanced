using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.Entities;

public class Schedule
{
    public int Id { get; set; }

    public int ServiceId { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    [Range(ValidationConstants.MinimumSessionCapacity, ValidationConstants.MaximumSessionCapacity)]
    public int Capacity { get; set; }

    [MaxLength(ValidationConstants.StandardTextMaxLength)]
    public string Location { get; set; } = null!;

    [MaxLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }

    public Service Service { get; set; } = null!;

    public ICollection<DogSchedule> DogSchedules { get; set; } = new List<DogSchedule>();
}