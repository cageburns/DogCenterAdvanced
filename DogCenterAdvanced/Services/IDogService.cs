using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services;


public interface IDogService
{
    Task<IEnumerable<DogListViewModel>> GetAllDogsAsync(string? searchQuery = null);

    Task<DogDetailsViewModel> GetDogDetailsByIdAsync(int id);

    Task<bool> IsDogOwnedByUserAsync(int dogId, string identityUserId);

    Task<DogCreateViewModel> GetDogCreateViewModelAsync();

    Task CreateDogAsync(DogCreateViewModel model);

    Task<DogEditViewModel> GetDogForEditAsync(int id);

    Task EditDogAsync(DogEditViewModel model);

    Task DeleteDogAsync(int id);
}