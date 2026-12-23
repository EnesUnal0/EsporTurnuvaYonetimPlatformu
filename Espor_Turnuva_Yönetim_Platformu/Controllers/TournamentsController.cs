using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    public class TournamentsController : BaseController
    {
        private readonly ITournamentService _tournaments;
        private readonly ITournamentEntryService _entries;

        public TournamentsController(
            ITournamentService tournaments,
            ITournamentEntryService entries)
        {
            _tournaments = tournaments;
            _entries = entries;
        }

        // GET /Tournaments?search=...&gameId=1&status=2&p=1
        public async Task<IActionResult> Index(
            string? search, int? gameId, TournamentStatus? status, int p = 1)
        {
            return View(await _tournaments.GetListAsync(search, gameId, status, p));
        }

        // GET /Tournaments/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var model = await _tournaments.GetDetailsAsync(
                id, CurrentUserId, includeDraft: false);

            return model == null ? NotFound() : View(model);
        }

        // POST /Tournaments/Apply
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Apply(int tournamentId, int teamId)
        {
            Notify(await _entries.ApplyAsync(tournamentId, teamId, CurrentUserId!));

            return RedirectToAction(nameof(Details), new { id = tournamentId });
        }

        // POST /Tournaments/Withdraw
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Withdraw(int entryId, int tournamentId)
        {
            Notify(await _entries.WithdrawAsync(entryId, CurrentUserId!));

            return RedirectToAction(nameof(Details), new { id = tournamentId });
        }
    }
}
