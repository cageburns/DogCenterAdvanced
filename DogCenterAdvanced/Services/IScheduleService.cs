using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services
{
    public interface IScheduleService
    {
        Task<IEnumerable<ScheduleListViewModel>> GetSchedulesAsync(string sessionFilter = "Current");

        Task<ScheduleDetailsViewModel> GetScheduleDetailsByIdAsync(int id);

        Task<ScheduleCreateViewModel> GetScheduleCreateViewModelAsync();

        Task<int> CreateScheduleAsync(ScheduleCreateViewModel model);

        Task<ScheduleEditViewModel> GetScheduleForEditAsync(int id);

        Task EditScheduleAsync(ScheduleEditViewModel model);

        Task DeleteScheduleAsync(int id);
    }
}