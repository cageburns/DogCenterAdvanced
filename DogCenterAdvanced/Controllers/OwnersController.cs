using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Controllers;

[Authorize(Roles = "Admin,Doctor")]
public class OwnersController : Controller
{
    private readonly IOwnerService _ownerService;

    public OwnersController(IOwnerService ownerService)
    {
        _ownerService = ownerService;
    }

    public async Task<IActionResult> Index(string? searchQuery)
    {
        var owners = await _ownerService.GetAllOwnersAsync(searchQuery);

        ViewData["SearchQuery"] = searchQuery;

        return View(owners);
    }

    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var owner = await _ownerService.GetOwnerDetailsByIdAsync(id);

            return View(owner);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }


    //[Authorize(Roles = "Admin")]
    //[HttpGet]
    //public async Task<IActionResult> Create()
    //{
    //    var model = await _ownerService.GetOwnerCreateViewModelAsync();

    //    return View(model);
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create(OwnerCreateViewModel model)
    //{
    //    if (!ModelState.IsValid)
    //    {
    //        var createModel = await _ownerService.GetOwnerCreateViewModelAsync();
    //        model.AvailableUsers = createModel.AvailableUsers;

    //        return View(model);
    //    }

    //    try
    //    {
    //        await _ownerService.CreateOwnerAsync(model);
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        ModelState.AddModelError(nameof(model.IdentityUserId), ex.Message);

    //        var createModel = await _ownerService.GetOwnerCreateViewModelAsync();
    //        model.AvailableUsers = createModel.AvailableUsers;

    //        return View(model);
    //    }

    //    TempData["SuccessMessage"] = "Person recordcreated successfully!";

    //    return RedirectToAction(nameof(Index));
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpGet]
    //public async Task<IActionResult> Edit(int id)
    //{
    //    try
    //    {
    //        var owner = await _ownerService.GetOwnerForEditAsync(id);

    //        return View(owner);
    //    }
    //    catch (ArgumentException)
    //    {
    //        return NotFound();
    //    }
    //}


    //[Authorize(Roles = "Admin")]
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(int id, OwnerEditViewModel model)
    //{
    //    if (id != model.Id)
    //    {
    //        return BadRequest();
    //    }

    //    if (!ModelState.IsValid)
    //    {
    //        var editModel = await _ownerService.GetOwnerForEditAsync(id);
    //        model.AvailableUsers = editModel.AvailableUsers;

    //        return View(model);
    //    }

    //    try
    //    {
    //        await _ownerService.EditOwnerAsync(model);

    //        TempData["SuccessMessage"] = "Person record updated successfully!";

    //        return RedirectToAction(nameof(Index));
    //    }
    //    catch (InvalidOperationException ex)
    //    {
    //        ModelState.AddModelError(nameof(model.IdentityUserId), ex.Message);

    //        var editModel = await _ownerService.GetOwnerForEditAsync(id);
    //        model.AvailableUsers = editModel.AvailableUsers;

    //        return View(model);
    //    }
    //    catch (ArgumentException)
    //    {
    //        return NotFound();
    //    }
    //}
}