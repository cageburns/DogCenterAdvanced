using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Controllers;

public class SchedulesController : Controller
{
    private readonly IScheduleService _scheduleService;

    public SchedulesController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var schedules = await _scheduleService.GetSchedulesAsync();

        return View(schedules);
    }
}