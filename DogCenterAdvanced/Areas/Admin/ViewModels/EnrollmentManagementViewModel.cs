using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DogCenterAdvanced.Areas.Admin.ViewModels
{
    public class EnrollmentManagementViewModel
    {
        public int ScheduleId { get; set; }

        public string? ServiceName { get; set; }

        public DateTime StartsAt { get; set; }

        public List<EnrollmentListItemViewModel> Enrollments { get; set; } = new();
    }
}