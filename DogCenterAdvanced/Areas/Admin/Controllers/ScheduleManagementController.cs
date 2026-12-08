using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ScheduleManagementController : Controller
{
    private readonly IScheduleService _scheduleService;

    public ScheduleManagementController(IScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _scheduleService.GetScheduleCreateViewModelAsync();

        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ScheduleCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var createModel = await _scheduleService.GetScheduleCreateViewModelAsync();
            model.AvailableServices = createModel.AvailableServices;

            return View(model);
        }

        try
        {
            int scheduleId = await _scheduleService.CreateScheduleAsync(model);

            TempData["SuccessMessage"] = "Session created successfully!";

            return RedirectToAction("Details", "Schedules", new { area = "", id = scheduleId });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            var createModel = await _scheduleService.GetScheduleCreateViewModelAsync();
            model.AvailableServices = createModel.AvailableServices;

            return View(model);
        }
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var schedule = await _scheduleService.GetScheduleForEditAsync(id);

            return View(schedule);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, ScheduleEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            var createModel = await _scheduleService.GetScheduleCreateViewModelAsync();
            model.AvailableServices = createModel.AvailableServices;

            return View(model);
        }

        try
        {
            await _scheduleService.EditScheduleAsync(model);

            TempData["SuccessMessage"] = "Session updated successfully!";

            return RedirectToAction("Details", "Schedules", new { area = "", id = model.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.Capacity), ex.Message);

            var createModel = await _scheduleService.GetScheduleCreateViewModelAsync();

            model.AvailableServices = createModel.AvailableServices;

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
    {
        try
        {
            await _scheduleService.DeleteScheduleAsync(id);

            TempData["SuccessMessage"] = "Session deleted successfully!";

            return RedirectToAction("Index", "Schedules", new { area = "" });
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

}