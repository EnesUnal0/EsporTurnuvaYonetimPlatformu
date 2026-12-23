using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ITournamentService _tournaments;
        private readonly IMatchService _matches;

        public HomeController(ITournamentService tournaments, IMatchService matches)
        {
            _tournaments = tournaments;
            _matches = matches;
        }

        public async Task<IActionResult> Index()
        {
            return View(new HomeViewModel
            {
                FeaturedMatch = await _matches.GetFeaturedAsync(),
                Tournaments = await _tournaments.GetHomeListAsync(6)
            });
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
