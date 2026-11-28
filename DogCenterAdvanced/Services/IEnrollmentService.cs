using DogCenterAdvanced.Models.ViewModels;

namespace DogCenterAdvanced.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentCreateViewModel> GetEnrollmentCreateViewModelAsync(int scheduleId, string identityUserId, bool isAdmin);
        Task CreateEnrollmentAsync(EnrollmentCreateViewModel model, string identityUserId, bool isAdmin);
    }
}