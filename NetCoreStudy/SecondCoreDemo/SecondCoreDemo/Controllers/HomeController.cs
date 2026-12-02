using Microsoft.AspNetCore.Mvc;
using SecondCoreDemo.Models;
using System.Diagnostics;
using SecondCoreDemo.Filters;

namespace SecondCoreDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Message"] = "Hello World!";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewBag.Message = "Hello World!";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
