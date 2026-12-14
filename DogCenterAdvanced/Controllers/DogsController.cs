using DogCenterAdvanced.Services;
using DogCenterAdvanced.Models.ViewModels;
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
    private readonly IEnrollmentService _enrollmentService;

    public DogsController(IDogService dogService, IMedicalRecordService medicalRecordService, IEnrollmentService enrollmentService, UserManager<IdentityUser> userManager)
    {
        _dogService = dogService;
        _medicalRecordService = medicalRecordService;        
        _userManager = userManager;
        _enrollmentService = enrollmentService;
    }


    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Index(string? searchQuery, int pageNumber = 1, string archiveFilter = "Active")
    {
        const int pageSize = 6;

        int totalDogs = await _dogService.GetDogsCountAsync(searchQuery, archiveFilter);

        int totalPages = (int)Math.Ceiling(totalDogs / (double)pageSize);

        if (pageNumber < 1 || pageNumber > Math.Max(1, totalPages))
        {
            pageNumber = 1;
        }

        var dogs = await _dogService.GetAllDogsAsync(searchQuery, pageNumber, pageSize, archiveFilter);

        var model = new DogsAllIndexViewModel
        {
            Dogs = dogs,
            SearchQuery = searchQuery,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            ArchiveFilter = archiveFilter
        };

        model.StartPageIndex = Math.Max(
            1,
            Math.Min(
                pageNumber - model.ShowingPages / 2,
                totalPages - model.ShowingPages + 1
            )
        );

        return View(model);
    }


    [Authorize(Roles = "Admin,Doctor,User")]
    public async Task<IActionResult> Details(int id, string medicalRecordFilter = "Active", string enrollmentFilter = "Current")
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

            if (!User.IsInRole("Admin") && !User.IsInRole("Doctor"))
            {
                medicalRecordFilter = "Active";
            }

            if (medicalRecordFilter == "Archived")
            {
                dog.MedicalRecords = dog.MedicalRecords
                    .Where(m => m.IsArchived)
                    .ToList();
            }
            else if (medicalRecordFilter != "All")
            {
                medicalRecordFilter = "Active";

                dog.MedicalRecords = dog.MedicalRecords
                    .Where(m => !m.IsArchived)
                    .ToList();
            }

            dog.MedicalRecordFilter = medicalRecordFilter;

            dog.EnrollmentFilter = enrollmentFilter;

            dog.Enrollments = await _enrollmentService.GetDogEnrollmentsAsync(id, enrollmentFilter);

            return View(dog);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}