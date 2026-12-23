using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    // Kullanıcı yalnızca kendi profilini görür: id adres çubuğundan değil,
    // giriş çerezinden (CurrentUserId) alınır.
    [Authorize]
    public class ProfileController : BaseController
    {
        private readonly IUserService _users;

        public ProfileController(IUserService users)
        {
            _users = users;
        }

        public async Task<IActionResult> Index()
        {
            var model = await _users.GetProfileAsync(CurrentUserId!);

            return model == null ? NotFound() : View(model);
        }

        public async Task<IActionResult> Edit()
        {
            var profile = await _users.GetProfileAsync(CurrentUserId!);

            return profile == null
                ? NotFound()
                : View(new ProfileEditViewModel { FullName = profile.FullName });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProfileEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Notify(await _users.UpdateProfileAsync(CurrentUserId!, model));

            return RedirectToAction(nameof(Index));
        }
    }
}
