using DogCenterAdvanced.Areas.Admin.ViewModels;

namespace DogCenterAdvanced.Services
{
    public interface IScheduleService
    {
        Task<ScheduleCreateViewModel> GetScheduleCreateViewModelAsync();
        Task CreateScheduleAsync(ScheduleCreateViewModel model);
    }
}