using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace DogCenterAdvanced.Controllers;

[Authorize]
public class DogsController : Controller
{

    private readonly IDogService _dogService;
    private readonly IMedicalRecordService _medicalRecordService;
    private readonly UserManager<IdentityUser> _userManager;

    public DogsController(IDogService dogService, IMedicalRecordService medicalRecordService, UserManager<IdentityUser> userManager)
    {
        _dogService = dogService;
        _medicalRecordService = medicalRecordService;
        _userManager = userManager;
    }


    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Index(string? searchQuery)
    {
        var dogs = await _dogService.GetAllDogsAsync(searchQuery);

        ViewData["SearchQuery"] = searchQuery;

        return View(dogs);
    }


    [Authorize(Roles = "Admin,Doctor,User")]
    public async Task<IActionResult> Details(int id)
    {
        if (!User.IsInRole("Admin") && !User.IsInRole("Doctor"))
        {
            var identityUserId = _userManager.GetUserId(User);

            if (identityUserId == null || !await _dogService.IsDogOwnedByUserAsync(id, identityUserId))
            {
                return NotFound();
            }
        }

        try
        {
            var dog = await _dogService.GetDogDetailsByIdAsync(id);

            dog.MedicalRecords = await _medicalRecordService.GetMedicalRecordsByDogIdAsync(id);

            return View(dog);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}