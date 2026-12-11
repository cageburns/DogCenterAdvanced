using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services;


public interface IDogService
{
    Task<IEnumerable<DogListViewModel>> GetAllDogsAsync(string? searchQuery, int pageNumber, int pageSize, string archiveFilter = "Active");

    Task<int> GetDogsCountAsync(string? searchQuery = null, string archiveFilter = "Active");

    Task<DogDetailsViewModel> GetDogDetailsByIdAsync(int id);

    Task<bool> IsDogOwnedByUserAsync(int dogId, string identityUserId);

    Task<DogCreateViewModel> GetDogCreateViewModelAsync();

    Task<int> CreateDogAsync(DogCreateViewModel model);

    Task<DogEditViewModel> GetDogForEditAsync(int id);

    Task EditDogAsync(DogEditViewModel model);

    Task DeleteDogAsync(int id);
}