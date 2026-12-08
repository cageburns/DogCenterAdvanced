using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OwnerManagementController : Controller
{
    private readonly IOwnerService _ownerService;

    public OwnerManagementController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _ownerService.GetOwnerCreateViewModelAsync();

        return View(model);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OwnerCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var createModel = await _ownerService.GetOwnerCreateViewModelAsync();
            model.AvailableUsers = createModel.AvailableUsers;

            return View(model);
        }

        try
        {
            int ownerId = await _ownerService.CreateOwnerAsync(model);

            TempData["SuccessMessage"] = "Owner record created successfully!";

            return RedirectToAction("Details", "Owners", new { area = "", id = ownerId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.IdentityUserId), ex.Message);

            var createModel = await _ownerService.GetOwnerCreateViewModelAsync();
            model.AvailableUsers = createModel.AvailableUsers;

            return View(model);
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var owner = await _ownerService.GetOwnerForEditAsync(id);

            return View(owner);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, OwnerEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }        

        try
        {
            if (!ModelState.IsValid)
            {
                var editModel = await _ownerService.GetOwnerForEditAsync(id);
                model.AvailableUsers = editModel.AvailableUsers;

                return View(model);
            }

            await _ownerService.EditOwnerAsync(model);

            TempData["SuccessMessage"] = "Owner record updated successfully!";

            return RedirectToAction("Details", "Owners", new { area = "", id = model.Id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.IdentityUserId), ex.Message);

            var editModel = await _ownerService.GetOwnerForEditAsync(id);
            model.AvailableUsers = editModel.AvailableUsers;

            return View(model);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}