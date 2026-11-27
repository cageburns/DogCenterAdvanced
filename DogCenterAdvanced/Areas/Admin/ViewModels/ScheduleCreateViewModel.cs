using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Areas.Admin.ViewModels
{
    public class ScheduleCreateViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a service.")]
        public int ServiceId { get; set; }

        [Required]
        [Range(ValidationConstants.MinimumServiceDuration, ValidationConstants.MaximumServiceDuration)]
        public int? DurationMinutes { get; set; }

        [Required]
        [Range(ValidationConstants.MinimumSessionCapacity, ValidationConstants.MaximumSessionCapacity)]
        public int? Capacity { get; set; }

        public IEnumerable<ScheduleServiceOptionViewModel> AvailableServices { get; set; } = new List<ScheduleServiceOptionViewModel>();

        [Required]
        public DateTime? StartsAt { get; set; }

        [Required]
        [StringLength(ValidationConstants.StandardTextMaxLength)]
        public string Location { get; set; } = null!;

        [StringLength(ValidationConstants.LongTextMaxLength)]
        public string? Notes { get; set; }
    }
}