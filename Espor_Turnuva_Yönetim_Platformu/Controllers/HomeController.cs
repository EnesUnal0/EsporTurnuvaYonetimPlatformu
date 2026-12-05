using Espor_Turnuva_Yönetim_Platformu.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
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
