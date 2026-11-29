using DogCenterAdvanced.Models.Enums;

namespace DogCenterAdvanced.Models.ViewModels
{
    public class DogDetailsEnrollmentViewModel
    {
        public int ScheduleId { get; set; }

        public string ServiceName { get; set; } = null!;

        public DateTime StartsAt { get; set; }

        public EnrollmentStatus Status { get; set; }

        public bool HasAttended { get; set; }
    }
}