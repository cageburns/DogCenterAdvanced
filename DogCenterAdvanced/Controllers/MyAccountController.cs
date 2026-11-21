using DogCenterAdvanced.Services;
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
}