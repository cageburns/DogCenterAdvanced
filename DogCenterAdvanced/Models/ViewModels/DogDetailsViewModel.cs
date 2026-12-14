namespace DogCenterAdvanced.Models.ViewModels;

public class DogDetailsViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Breed { get; set; } = null!;

    public DateTime Birthday { get; set; }

    public string MicrochipId { get; set; } = null!;

    public DateTime RegistrationDate { get; set; }

    public bool IsVip { get; set; }

    public string? Notes { get; set; }

    public int OwnerId { get; set; }

    public string OwnerName { get; set; } = null!;

    public IEnumerable<MedicalRecordListViewModel> MedicalRecords { get; set; } = new List<MedicalRecordListViewModel>();

    public IEnumerable<DogDetailsEnrollmentViewModel> Enrollments { get; set; } = new List<DogDetailsEnrollmentViewModel>();

    public string MedicalRecordFilter { get; set; } = "Active";

    public string EnrollmentFilter { get; set; } = "Current";

    public bool IsArchived { get; set; }
}