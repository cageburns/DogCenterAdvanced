namespace DogCenterAdvanced.Models.ViewModels;

public class DogsAllIndexViewModel
{
    public IEnumerable<DogListViewModel> Dogs { get; set; } = new List<DogListViewModel>();

    public string? SearchQuery { get; set; }

    public int PageNumber { get; set; } = 1;

    public int TotalPages { get; set; }

    public int ShowingPages { get; set; } = 3;

    public int StartPageIndex { get; set; } = 1;

    public string ArchiveFilter { get; set; } = "Active";
}