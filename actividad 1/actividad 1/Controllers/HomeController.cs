using actividad_1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace actividad_1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // La pantalla de inicio del sistema es el listado de órdenes.
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Ordenes");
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
