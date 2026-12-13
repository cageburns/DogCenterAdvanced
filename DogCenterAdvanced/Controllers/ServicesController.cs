using DogCenterAdvanced.Services;
using DogCenterAdvanced.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DogCenter.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IServiceService _serviceService;

        public ServicesController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(string? searchQuery, string archiveFilter = "Active")
        {
            if (!User.IsInRole("Admin"))
            {
                archiveFilter = "Active";
            }

            ViewBag.SearchQuery = searchQuery;
            ViewBag.ArchiveFilter = archiveFilter;

            if (string.IsNullOrWhiteSpace(searchQuery) && archiveFilter == "Active")
            {
                return View();
            }

            var services = await _serviceService.GetServicesAsync(searchQuery: searchQuery, archiveFilter: archiveFilter);

            return View(services);
        }


        [HttpGet]
        public async Task<IActionResult> ByType(string serviceType, string archiveFilter = "Active")
        {
            if (!User.IsInRole("Admin"))
            {
                archiveFilter = "Active";
            }

            ViewBag.ArchiveFilter = archiveFilter;
            ViewBag.ServiceType = serviceType;

            var services = await _serviceService.GetServicesAsync(serviceType, archiveFilter: archiveFilter);

            return View(services);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var service = await _serviceService.GetServiceDetailsByIdAsync(id);

                if (service.IsArchived && !User.IsInRole("Admin"))
                {
                    return NotFound();
                }

                return View(service);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
    }
}
