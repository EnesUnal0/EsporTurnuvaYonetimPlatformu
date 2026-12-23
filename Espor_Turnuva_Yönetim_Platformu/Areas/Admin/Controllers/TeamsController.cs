using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    public class TeamsController : AdminBaseController
    {
        private readonly ITeamService _teams;
        private readonly IGameService _games;

        public TeamsController(ITeamService teams, IGameService games)
        {
            _teams = teams;
            _games = games;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Games = await _games.GetSelectListAsync(onlyActive: false);
            return View();
        }

        public async Task<IActionResult> List(DataTableRequest request, int? gameId)
        {
            return Json(await _teams.GetTableAsync(request, gameId));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _teams.GetDetailsAsync(id, CurrentUserId, isAdmin: true);

            return model == null ? NotFound() : View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _teams.GetFormAsync(id);

            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TeamFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _teams.UpdateAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            Notify(result);
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        [HttpPost]
        public async Task<IActionResult> AddMember(int teamId, string? email)
        {
            Notify(await _teams.AddMemberAsync(teamId, email));

            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveMember(int teamId, int memberId)
        {
            Notify(await _teams.RemoveMemberAsync(teamId, memberId));

            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        [HttpPost]
        public async Task<IActionResult> MakeCaptain(int teamId, int memberId)
        {
            Notify(await _teams.MakeCaptainAsync(teamId, memberId));

            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            return ResultJson(await _teams.DeleteAsync(id));
        }
    }
}
