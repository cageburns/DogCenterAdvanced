namespace DogCenterAdvanced.Models.ViewModels;

public class OwnersAllIndexViewModel
{
    public const int PageSize = 5;
    public IEnumerable<OwnerListViewModel> Owners { get; set; } = new List<OwnerListViewModel>();

    public string? SearchQuery { get; set; }

    public int PageNumber { get; set; } = 1;

    public int TotalPages { get; set; }

    public int ShowingPages { get; set; } = 3;

    public int StartPageIndex { get; set; } = 1;

    public string ArchiveFilter { get; set; } = "Active";
}