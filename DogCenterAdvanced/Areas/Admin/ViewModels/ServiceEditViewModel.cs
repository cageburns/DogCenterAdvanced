using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Areas.Admin.ViewModels
{
    public class ServiceEditViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(ValidationConstants.StandardTextMaxLength)]
        public string ServiceName { get; set; } = null!;

        [Required]
        [StringLength(ValidationConstants.ShortTextMaxLength)]
        public string ServiceType { get; set; } = null!;

        [Range(typeof(decimal), ValidationConstants.MinimumServicePrice, ValidationConstants.MaximumServicePrice)]
        public decimal Price { get; set; }

        [Range(ValidationConstants.MinimumServiceDuration, ValidationConstants.MaximumServiceDuration)]
        public int? DurationMinutes { get; set; }

        [Range(ValidationConstants.MinimumSessionCapacity, ValidationConstants.MaximumSessionCapacity)]
        public int? Capacity { get; set; }

        [Required]
        [StringLength(ValidationConstants.LongTextMaxLength)]
        public string Description { get; set; } = null!;

        public bool IsArchived { get; set; }
    }
}