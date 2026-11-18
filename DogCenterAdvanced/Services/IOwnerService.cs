using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services;

public interface IOwnerService
{
    Task<IEnumerable<OwnerListViewModel>> GetAllOwnersAsync();

    Task<OwnerDetailsViewModel> GetOwnerDetailsByIdAsync(int id);

    Task CreateOwnerAsync(OwnerCreateViewModel model);

    Task<OwnerEditViewModel> GetOwnerForEditAsync(int id);

    Task EditOwnerAsync(OwnerEditViewModel model);
}