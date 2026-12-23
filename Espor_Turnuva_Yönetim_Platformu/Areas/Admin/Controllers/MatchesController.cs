using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    public class MatchesController : AdminBaseController
    {
        private readonly IMatchService _matches;

        public MatchesController(IMatchService matches)
        {
            _matches = matches;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(DataTableRequest request, MatchStatus? status)
        {
            return Json(await _matches.GetTableAsync(request, status));
        }

        // Maç tarihi ve sonucu giriş ekranı
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _matches.GetFormAsync(id);

            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(MatchFormViewModel model)
        {
            // Takım adları formdan gelmez, veritabanından yeniden okunur
            model.Match = await _matches.GetCardAsync(model.Id);

            if (model.Match == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _matches.UpdateAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            Notify(result);
            return RedirectToAction(
                "Details", "Tournaments", new { id = model.Match.TournamentId });
        }
    }
}
