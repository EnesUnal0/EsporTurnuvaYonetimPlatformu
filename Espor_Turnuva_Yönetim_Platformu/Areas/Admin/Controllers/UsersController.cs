using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    public class UsersController : AdminBaseController
    {
        private readonly IUserService _users;

        public UsersController(IUserService users)
        {
            _users = users;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(DataTableRequest request)
        {
            return Json(await _users.GetTableAsync(request));
        }

        // Kullanıcıyı pasif / aktif yapar
        [HttpPost]
        public async Task<IActionResult> ToggleLock(string id)
        {
            return ResultJson(await _users.ToggleLockAsync(id));
        }
    }
}
