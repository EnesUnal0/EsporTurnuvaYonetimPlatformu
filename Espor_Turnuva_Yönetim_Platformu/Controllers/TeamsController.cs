using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    public class TeamsController : BaseController
    {
        private readonly ITeamService _teams;
        private readonly IGameService _games;

        public TeamsController(ITeamService teams, IGameService games)
        {
            _teams = teams;
            _games = games;
        }

        // ---------- HERKESE AÇIK ----------

        public async Task<IActionResult> Index(string? search, int? gameId, int p = 1)
        {
            return View(await _teams.GetListAsync(search, gameId, p));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _teams.GetDetailsAsync(id, CurrentUserId, IsAdmin);

            return model == null ? NotFound() : View(model);
        }

        // ---------- GİRİŞ YAPAN KULLANICI ----------

        [Authorize]
        public async Task<IActionResult> Create()
        {
            return View(new TeamFormViewModel
            {
                Games = await _games.GetSelectListAsync(onlyActive: true)
            });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(TeamFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _teams.CreateAsync(model, CurrentUserId!);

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

        // ---------- YALNIZCA TAKIMIN KAPTANI VEYA ADMIN ----------
        // Her metotta CanManageAsync kontrolü var. Böylece adres çubuğunda
        // id değiştirerek başkasının takımı düzenlenemez.

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            if (!await CanManageAsync(id))
                return Forbid();

            var model = await _teams.GetFormAsync(id);

            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(TeamFormViewModel model)
        {
            if (!await CanManageAsync(model.Id))
                return Forbid();

            if (ModelState.IsValid)
            {
                var result = await _teams.UpdateAsync(model);

                if (result.Success)
                {
                    Notify(result);
                    return RedirectToAction(nameof(Details), new { id = model.Id });
                }

                ModelState.AddModelError(string.Empty, result.Message);
            }

            return View(model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await CanManageAsync(id))
                return Forbid();

            var result = await _teams.DeleteAsync(id);
            Notify(result);

            return result.Success
                ? RedirectToAction("Index", "Profile")
                : RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddMember(int teamId, string? email)
        {
            if (!await CanManageAsync(teamId))
                return Forbid();

            Notify(await _teams.AddMemberAsync(teamId, email));

            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> RemoveMember(int teamId, int memberId)
        {
            if (!await CanManageAsync(teamId))
                return Forbid();

            Notify(await _teams.RemoveMemberAsync(teamId, memberId));

            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> MakeCaptain(int teamId, int memberId)
        {
            if (!await CanManageAsync(teamId))
                return Forbid();

            Notify(await _teams.MakeCaptainAsync(teamId, memberId));

            return RedirectToAction(nameof(Details), new { id = teamId });
        }

        private Task<bool> CanManageAsync(int teamId)
        {
            return _teams.CanManageAsync(teamId, CurrentUserId!, IsAdmin);
        }
    }
}
