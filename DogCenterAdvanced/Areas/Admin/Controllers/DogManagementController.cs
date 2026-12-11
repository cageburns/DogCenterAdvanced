using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DogManagementController : Controller
{
    private readonly IDogService _dogService;

    public DogManagementController(IDogService dogService)
    {
        _dogService = dogService;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _dogService.GetDogCreateViewModelAsync();

        return View(model);
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DogCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var createModel = await _dogService.GetDogCreateViewModelAsync();

            model.Owners = createModel.Owners;

            return View(model);
        }

        try
        {
            int dogId = await _dogService.CreateDogAsync(model);

            TempData["SuccessMessage"] = "Dog registered successfully!";

            return RedirectToAction("Details", "Dogs", new { area = "", id = dogId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.OwnerId), ex.Message);

            var createModel = await _dogService.GetDogCreateViewModelAsync();

            model.Owners = createModel.Owners;

            return View(model);
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var dog = await _dogService.GetDogForEditAsync(id);

            return View(dog);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, DogEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        try
        {
            if (!ModelState.IsValid)
            {
                var editModel = await _dogService.GetDogForEditAsync(id);

                model.Owners = editModel.Owners;

                return View(model);
            }

            await _dogService.EditDogAsync(model);

            TempData["SuccessMessage"] = "Dog information updated successfully!";

            return RedirectToAction("Details", "Dogs", new { area = "", id = model.Id });
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            var editModel = await _dogService.GetDogForEditAsync(id);

            model.Owners = editModel.Owners;

            return View(model);
        }
    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _dogService.DeleteDogAsync(id);

            TempData["SuccessMessage"] = "Dog record deleted!";

            return RedirectToAction("Index", "Dogs", new { area = "" });
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}
