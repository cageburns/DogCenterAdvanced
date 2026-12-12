using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services;

public interface IOwnerService
{
    Task<IEnumerable<OwnerListViewModel>> GetAllOwnersAsync(string? searchQuery, int pageNumber, int pageSize, string archiveFilter = "Active");

    Task<int> GetOwnersCountAsync(string? searchQuery = null, string archiveFilter = "Active");

    Task<MyAccountViewModel?> GetMyAccountAsync(string identityUserId);

    Task<OwnerDetailsViewModel> GetOwnerDetailsByIdAsync(int id);

    Task<OwnerCreateViewModel> GetOwnerCreateViewModelAsync();

    Task<int> CreateOwnerAsync(OwnerCreateViewModel model);

    Task<OwnerEditViewModel> GetOwnerForEditAsync(int id);

    Task EditOwnerAsync(OwnerEditViewModel model);

    Task EditMyAccountAsync(string identityUserId, MyAccountEditViewModel model);
}