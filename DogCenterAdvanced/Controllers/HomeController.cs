using DogCenterAdvanced.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DogCenterAdvanced.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            Response.StatusCode = 500;

            return View("500", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }


        public IActionResult HttpError(int statusCode)
        {
            if (statusCode == 400 || statusCode == 403 || statusCode == 404)
            {
                Response.StatusCode = statusCode;
                return View(statusCode.ToString());
            }

            return StatusCode(statusCode);
        }


        public IActionResult AccessDenied()
        {
            return HttpError(403);
        }

    }
}
