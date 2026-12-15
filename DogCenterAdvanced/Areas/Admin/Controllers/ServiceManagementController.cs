using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ServiceManagementController : Controller
{
    private readonly IServiceService _serviceService;

    public ServiceManagementController(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }


    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new ServiceCreateViewModel());
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        int serviceId = await _serviceService.CreateServiceAsync(model);

        TempData["SuccessMessage"] = "Service created successfully!";

        return RedirectToAction("Details", "Services", new { area = "", id = serviceId });
    }


    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var service = await _serviceService.GetServiceForEditAsync(id);

            return View(service);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, ServiceEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _serviceService.EditServiceAsync(model);

            TempData["SuccessMessage"] = "Service updated successfully!";

            return RedirectToAction("Details", "Services", new { area = "", id = model.Id });
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            return View(model);
        }
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _serviceService.DeleteServiceAsync(id);

            TempData["SuccessMessage"] = "Service deleted!";

            return RedirectToAction("Index", "Services", new { area = "" });
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToAction("Details", "Services", new { area = "", id });
        }
    }
}