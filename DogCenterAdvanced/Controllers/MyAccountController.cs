using DogCenterAdvanced.Services;
using DogCenterAdvanced.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DogCenterAdvanced.Controllers;

[Authorize(Roles = "User")]
public class MyAccountController : Controller
{
    private readonly IOwnerService _ownerService;
    private readonly UserManager<IdentityUser> _userManager;

    public MyAccountController(
        IOwnerService ownerService, UserManager<IdentityUser> userManager)
    {
        _ownerService = ownerService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var identityUserId = _userManager.GetUserId(User);

        if (identityUserId == null)
        {
            return Unauthorized();
        }

        var model = await _ownerService.GetMyAccountAsync(identityUserId);

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }


    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var identityUserId = _userManager.GetUserId(User);

        if (identityUserId == null)
        {
            return Unauthorized();
        }

        var account = await _ownerService.GetMyAccountAsync(identityUserId);

        if (account == null || account.IsArchived)
        {
            return NotFound();
        }

        var model = new MyAccountEditViewModel
        {
            PhoneNumber = account.PhoneNumber,
            Email = account.Email
        };

        return View(model);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MyAccountEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var identityUserId = _userManager.GetUserId(User);

        if (identityUserId == null)
        {
            return Unauthorized();
        }

        try
        {
            await _ownerService.EditMyAccountAsync(identityUserId, model);

            TempData["SuccessMessage"] = "Your contact information has been updated!";

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}