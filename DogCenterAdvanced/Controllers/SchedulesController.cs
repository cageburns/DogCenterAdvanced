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


    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var schedule = await _scheduleService.GetScheduleDetailsByIdAsync(id);

            return View(schedule);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}