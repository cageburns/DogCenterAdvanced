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
        public async Task<IActionResult> Index(string? searchQuery)
        {
            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                return View();
            }

            var services = await _serviceService.GetServicesAsync(searchQuery: searchQuery);

            ViewBag.SearchQuery = searchQuery;

            return View(services);
        }


        [HttpGet]
        public async Task<IActionResult> ByType(string serviceType)
        {
            var services = await _serviceService.GetServicesAsync(serviceType);

            return View(services);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var service = await _serviceService.GetServiceDetailsByIdAsync(id);

                return View(service);
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
        }
    }
}
