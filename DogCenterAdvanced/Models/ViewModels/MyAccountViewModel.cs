namespace DogCenterAdvanced.Models.ViewModels;

public class MyAccountViewModel
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public IEnumerable<DogListViewModel> Dogs { get; set; } = new List<DogListViewModel>();

    public bool IsArchived { get; set; }
}