using DogCenterAdvanced.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DogCenterAdvanced.Areas.Admin.ViewModels
{
    public class EnrollmentListItemViewModel
    {
        public int DogId { get; set; }

        public string? DogName { get; set; }

        public string? OwnerName { get; set; }

        public EnrollmentStatus Status { get; set; }

        public bool HasAttended { get; set; }
    }
}