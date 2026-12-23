using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    public class AnnouncementsController : AdminBaseController
    {
        private readonly IAnnouncementService _announcements;
        private readonly ITournamentService _tournaments;

        public AnnouncementsController(
            IAnnouncementService announcements,
            ITournamentService tournaments)
        {
            _announcements = announcements;
            _tournaments = tournaments;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(DataTableRequest request)
        {
            return Json(await _announcements.GetTableAsync(request));
        }

        public async Task<IActionResult> Create()
        {
            return View(new AnnouncementFormViewModel
            {
                Tournaments = await _tournaments.GetSelectListAsync()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(AnnouncementFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Tournaments = await _tournaments.GetSelectListAsync();
                return View(model);
            }

            Notify(await _announcements.CreateAsync(model, CurrentUserId!));
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _announcements.GetFormAsync(id);

            if (model == null)
                return NotFound();

            model.Tournaments = await _tournaments.GetSelectListAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AnnouncementFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Tournaments = await _tournaments.GetSelectListAsync();
                return View(model);
            }

            Notify(await _announcements.UpdateAsync(model));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> TogglePublish(int id)
        {
            return ResultJson(await _announcements.TogglePublishAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            return ResultJson(await _announcements.DeleteAsync(id));
        }
    }
}
