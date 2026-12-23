using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Espor_Turnuva_Yönetim_Platformu.Controllers;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    // Admin alanındaki bütün controller'lar buradan türer.
    // Yetki kontrolü tek yerde olduğu için yeni bir controller'da unutulamaz.
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public abstract class AdminBaseController : BaseController
    {
        // AJAX isteklerine { success, message } biçiminde JSON döner
        protected IActionResult ResultJson(ServiceResult result)
        {
            return Json(new { success = result.Success, message = result.Message });
        }
    }
}
