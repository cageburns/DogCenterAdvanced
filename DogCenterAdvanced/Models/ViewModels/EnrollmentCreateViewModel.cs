using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DogCenterAdvanced.Models.ViewModels
{
    public class EnrollmentCreateViewModel
    {
        [Range(1, int.MaxValue)]
        public int ScheduleId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select the dog you want to enroll.")]
        public int DogId { get; set; }

        public IEnumerable<SelectListItem> AvailableDogs { get; set; } = new List<SelectListItem>();
    }
}
