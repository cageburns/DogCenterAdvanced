using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services
{
    public interface IScheduleService
    {
        Task<ScheduleCreateViewModel> GetScheduleCreateViewModelAsync();
        Task CreateScheduleAsync(ScheduleCreateViewModel model);
        Task<IEnumerable<ScheduleListViewModel>> GetSchedulesAsync();
    }
}