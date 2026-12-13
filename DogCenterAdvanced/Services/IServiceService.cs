using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceListViewModel>> GetServicesAsync(string? serviceType = null, string? searchQuery = null, string archiveFilter = "Active");

        Task<ServiceDetailsViewModel> GetServiceDetailsByIdAsync(int id);

        Task<int> CreateServiceAsync(ServiceCreateViewModel model);

        Task<ServiceEditViewModel> GetServiceForEditAsync(int id);

        Task EditServiceAsync(ServiceEditViewModel model);

        Task DeleteServiceAsync(int id);
    }
}