using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace DogCenterAdvanced.Controllers;

public class SchedulesController : Controller
{
    private readonly IScheduleService _scheduleService;
    private readonly IEnrollmentService _enrollmentService;
    private readonly UserManager<IdentityUser> _userManager;

    public SchedulesController(IScheduleService scheduleService,IEnrollmentService enrollmentService,UserManager<IdentityUser> userManager)
    {
        _scheduleService = scheduleService;
        _enrollmentService = enrollmentService;
        _userManager = userManager;
    }


    [HttpGet]
    public async Task<IActionResult> Index(string sessionFilter = "Current")
    {
        if (!User.IsInRole("Admin"))
        {
            sessionFilter = "Current";
        }

        ViewBag.SessionFilter = sessionFilter;

        var schedules = await _scheduleService.GetSchedulesAsync(sessionFilter);

        return View(schedules);
    }


    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var schedule = await _scheduleService.GetScheduleDetailsByIdAsync(id);

            if (User.IsInRole("Admin") || User.IsInRole("User"))
            {
                var identityUserId = _userManager.GetUserId(User);

                if (identityUserId != null)
                {
                    schedule.Enrollments = await _enrollmentService.GetScheduleEnrollmentsAsync(id, User.IsInRole("Admin"));
                }
            }

            return View(schedule);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}