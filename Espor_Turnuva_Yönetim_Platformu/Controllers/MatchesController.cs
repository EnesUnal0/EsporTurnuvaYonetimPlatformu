using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    public class MatchesController : BaseController
    {
        private readonly IMatchService _matches;

        public MatchesController(IMatchService matches)
        {
            _matches = matches;
        }

        // GET /Matches?results=true&p=2
        public async Task<IActionResult> Index(bool results = false, int p = 1)
        {
            return View(await _matches.GetListAsync(results, p));
        }
    }
}
