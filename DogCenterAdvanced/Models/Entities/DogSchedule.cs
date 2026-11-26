using DogCenterAdvanced.Models.Enums;

namespace DogCenterAdvanced.Models.Entities;

public class DogSchedule
{
    public int DogId { get; set; }

    public int ScheduleId { get; set; }

    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;

    public bool HasAttended { get; set; } = false;

    public Dog Dog { get; set; } = null!;

    public Schedule Schedule { get; set; } = null!;
}