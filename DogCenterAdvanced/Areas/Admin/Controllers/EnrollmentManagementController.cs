using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EnrollmentManagementController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentManagementController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(int scheduleId)
        {
            try
            {
                var model = await _enrollmentService.GetEnrollmentManagementViewModelAsync(scheduleId);
                return View(model);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(EnrollmentManagementViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _enrollmentService.UpdateEnrollmentsAsync(model);

                    TempData["SuccessMessage"] = "Enrollment details updated successfully!";

                    return RedirectToAction(nameof(Index), new { scheduleId = model.ScheduleId });
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            try
            {
                var currentModel = await _enrollmentService.GetEnrollmentManagementViewModelAsync(model.ScheduleId);

                return View(currentModel);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
    }
}