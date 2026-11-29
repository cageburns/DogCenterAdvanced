using DogCenterAdvanced.Models.Enums;

namespace DogCenterAdvanced.Models.ViewModels
{
    public class EnrolledDogsViewModel
    {
        public int DogId { get; set; }

        public string DogName { get; set; } = null!;

        public string? OwnerName { get; set; }

        public EnrollmentStatus Status { get; set; }

        public bool IsCurrentUsersDog { get; set; }

        public bool HasAttended { get; set; }
    }
}