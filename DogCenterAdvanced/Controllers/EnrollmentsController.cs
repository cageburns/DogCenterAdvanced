using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Controllers;

[Authorize(Roles = "Admin,User")]
public class EnrollmentsController : Controller
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly UserManager<IdentityUser> _userManager;

    public EnrollmentsController(
        IEnrollmentService enrollmentService,
        UserManager<IdentityUser> userManager)
    {
        _enrollmentService = enrollmentService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int scheduleId)
    {
        var identityUserId = _userManager.GetUserId(User);

        if (identityUserId == null)
        {
            return Unauthorized();
        }

        try
        {
            var model = await _enrollmentService.GetEnrollmentCreateViewModelAsync(scheduleId, identityUserId, User.IsInRole("Admin"));

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }



    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EnrollmentCreateViewModel model)
    {
        var identityUserId = _userManager.GetUserId(User);

        if (identityUserId == null)
        {
            return Unauthorized();
        }

        bool isAdmin = User.IsInRole("Admin");              

        try
        {
            if (!ModelState.IsValid)
            {
                var createModel = await _enrollmentService.GetEnrollmentCreateViewModelAsync(model.ScheduleId, identityUserId, isAdmin);

                model.AvailableDogs = createModel.AvailableDogs;

                return View(model);
            }

            await _enrollmentService.CreateEnrollmentAsync(model, identityUserId, isAdmin);

            TempData["SuccessMessage"] = isAdmin
                ? "Dog enrolled successfully!"
                : "Enrollment request submitted successfully!";

            return RedirectToAction("Details", "Schedules", new { id = model.ScheduleId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            var createModel = await _enrollmentService.GetEnrollmentCreateViewModelAsync(model.ScheduleId, identityUserId, isAdmin);

            model.AvailableDogs = createModel.AvailableDogs;

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int dogId, int scheduleId)
    {
        var identityUserId = _userManager.GetUserId(User);

        if (identityUserId == null)
        {
            return Unauthorized();
        }

        try
        {
            await _enrollmentService.CancelEnrollmentAsync(dogId, scheduleId, identityUserId, User.IsInRole("Admin"));

            TempData["SuccessMessage"] = "Enrollment cancelled successfully!";
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction("Details", "Dogs", new { id = dogId });
    }

}
