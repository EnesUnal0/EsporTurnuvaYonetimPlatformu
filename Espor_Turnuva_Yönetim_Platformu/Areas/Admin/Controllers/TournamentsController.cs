using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    public class TournamentsController : AdminBaseController
    {
        private readonly ITournamentService _tournaments;
        private readonly IMatchService _matches;
        private readonly IGameService _games;

        public TournamentsController(
            ITournamentService tournaments,
            IMatchService matches,
            IGameService games)
        {
            _tournaments = tournaments;
            _matches = matches;
            _games = games;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(
            DataTableRequest request, TournamentStatus? status)
        {
            return Json(await _tournaments.GetTableAsync(request, status));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _tournaments.GetDetailsAsync(
                id, userId: null, includeDraft: true);

            return model == null ? NotFound() : View(model);
        }

        public async Task<IActionResult> Create()
        {
            var nextWeek = TurkeyTime.Now.Date.AddDays(7).AddHours(20);

            return View(new TournamentFormViewModel
            {
                StartAt = nextWeek,
                Games = await _games.GetSelectListAsync(onlyActive: true)
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TournamentFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _tournaments.CreateAsync(model, CurrentUserId!);

                if (result.Success)
                {
                    Notify(result);
                    return RedirectToAction(nameof(Details), new { id = result.Id });
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }

            model.Games = await _games.GetSelectListAsync(onlyActive: true);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _tournaments.GetFormAsync(id);

            if (model == null)
                return NotFound();

            model.Games = await _games.GetSelectListAsync(onlyActive: false);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TournamentFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _tournaments.UpdateAsync(model);

                if (result.Success)
                {
                    Notify(result);
                    return RedirectToAction(nameof(Details), new { id = model.Id });
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }

            model.Games = await _games.GetSelectListAsync(onlyActive: false);
            return View(model);
        }

        // Taslak -> Başvuruya açık
        [HttpPost]
        public async Task<IActionResult> Publish(int id)
        {
            Notify(await _tournaments.PublishAsync(id));

            return RedirectToAction(nameof(Details), new { id });
        }

        // Başvuruya açık -> Devam ediyor (fikstür oluşur)
        [HttpPost]
        public async Task<IActionResult> Start(int id)
        {
            Notify(await _matches.StartTournamentAsync(id, CurrentUserId!));

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            Notify(await _tournaments.CancelAsync(id));

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            return ResultJson(await _tournaments.DeleteAsync(id));
        }
    }
}
