using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    public class GamesController : AdminBaseController
    {
        private readonly IGameService _games;

        public GamesController(IGameService games)
        {
            _games = games;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET /Admin/Games/List  (DataTables buraya AJAX isteği atar)
        public async Task<IActionResult> List(DataTableRequest request, bool? isActive)
        {
            return Json(await _games.GetTableAsync(request, isActive));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _games.GetDetailsAsync(id);

            return model == null ? NotFound() : View(model);
        }

        public IActionResult Create()
        {
            return View(new GameFormViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(GameFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _games.CreateAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            Notify(result);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _games.GetFormAsync(id);

            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GameFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _games.UpdateAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            Notify(result);
            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/Games/Delete/5 (AJAX) -> JSON
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            return ResultJson(await _games.DeleteAsync(id));
        }
    }
}
