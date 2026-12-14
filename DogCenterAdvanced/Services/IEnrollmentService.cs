using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Areas.Admin.ViewModels;

namespace DogCenterAdvanced.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentCreateViewModel> GetEnrollmentCreateViewModelAsync(int scheduleId, string identityUserId, bool isAdmin);

        Task CreateEnrollmentAsync(EnrollmentCreateViewModel model, string identityUserId, bool isAdmin);

        Task<EnrollmentManagementViewModel> GetEnrollmentManagementViewModelAsync(int scheduleId);

        Task UpdateEnrollmentsAsync(EnrollmentManagementViewModel model);

        Task<List<EnrolledDogsViewModel>> GetScheduleEnrollmentsAsync(int scheduleId, bool isAdmin);

        Task<List<DogDetailsEnrollmentViewModel>> GetDogEnrollmentsAsync(int dogId, string enrollmentFilter = "Current");

        Task CancelEnrollmentAsync(int dogId, int scheduleId, string identityUserId, bool isAdmin);
    }
}