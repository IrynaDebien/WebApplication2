using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication2.Models;
using WebApplication2.Services.Timestamp;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITimestampService _timestampService;

        public HomeController(ITimestampService timestampService, ILogger<HomeController> logger)
        {
            _timestampService = timestampService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Seconds"] = _timestampService.TimestampSeconds();
            ViewData["Milliseconds"] = _timestampService.TimestampMilliseconds();
            ViewData["EpochTime"] = _timestampService.EpochTime().ToString("yyyy-MM-dd HH:mm:ss");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
