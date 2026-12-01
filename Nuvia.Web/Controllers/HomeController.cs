using Microsoft.AspNetCore.Mvc;
using Nuvia.Web.Models;
using Nuvia.Web.Services;
using System.Diagnostics;

namespace Nuvia.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (SesionNuvia.EstaActiva(HttpContext))
            {
                return RedirectToAction("Index", "Catalogo");
            }

            return RedirectToAction("Login", "Auth");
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
