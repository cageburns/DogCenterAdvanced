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


    public async Task<IActionResult> Index(string? searchQuery, int pageNumber = 1, string archiveFilter = "Active")
    {
        const int pageSize = 5;

        int totalOwners = await _ownerService.GetOwnersCountAsync(searchQuery, archiveFilter);

        int totalPages = (int)Math.Ceiling(totalOwners / (double)pageSize);

        if (pageNumber < 1 || pageNumber > Math.Max(1, totalPages))
        {
            pageNumber = 1;
        }

        var owners = await _ownerService.GetAllOwnersAsync(searchQuery, pageNumber, pageSize, archiveFilter);

        var model = new OwnersAllIndexViewModel
        {
            Owners = owners,
            SearchQuery = searchQuery,
            PageNumber = pageNumber,
            TotalPages = totalPages,
            ArchiveFilter = archiveFilter
        };

        model.StartPageIndex = Math.Max(1, Math.Min(pageNumber - model.ShowingPages / 2, totalPages - model.ShowingPages + 1));

        return View(model);
    }


    public async Task<IActionResult> Details(int id, string dogFilter = "Active")
    {
        try
        {
            var owner = await _ownerService.GetOwnerDetailsByIdAsync(id);

            if (dogFilter == "Archived")
            {
                owner.Dogs = owner.Dogs
                    .Where(d => d.IsArchived)
                    .ToList();
            }
            else if (dogFilter != "All")
            {
                dogFilter = "Active";

                owner.Dogs = owner.Dogs
                    .Where(d => !d.IsArchived)
                    .ToList();
            }

            owner.DogFilter = dogFilter;

            return View(owner);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}