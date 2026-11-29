using DogCenterAdvanced.Areas.Admin.ViewModels;

namespace DogCenterAdvanced.Models.ViewModels
{
    public class ScheduleDetailsViewModel
    {
        public int Id { get; set; }

        public int ServiceId { get; set; }

        public string ServiceName { get; set; } = null!;

        public DateTime StartsAt { get; set; }

        public DateTime EndsAt { get; set; }

        public int Capacity { get; set; }

        public string Location { get; set; } = null!;

        public string? Notes { get; set; }

        public IEnumerable<EnrolledDogsViewModel> Enrollments { get; set; } = new List<EnrolledDogsViewModel>();
    }
}