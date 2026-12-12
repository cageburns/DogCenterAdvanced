namespace DogCenterAdvanced.Models.ViewModels;

public class OwnerDetailsViewModel
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Notes { get; set; }

    public IEnumerable<DogListViewModel> Dogs { get; set; } = new List<DogListViewModel>();

    public string DogFilter { get; set; } = "Active";

    public bool IsArchived { get; set; }
}