using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    // Dünyadan Maçlar: profesyonel espor maçları (PandaScore)
    public class WorldMatchesController : BaseController
    {
        private readonly IWorldMatchService _worldMatches;

        public WorldMatchesController(IWorldMatchService worldMatches)
        {
            _worldMatches = worldMatches;
        }

        // GET /WorldMatches?game=valorant&tab=past&p=2
        public async Task<IActionResult> Index(string? game, string? tab, int p = 1)
        {
            return View(await _worldMatches.GetListAsync(game, tab, p));
        }
    }
}
