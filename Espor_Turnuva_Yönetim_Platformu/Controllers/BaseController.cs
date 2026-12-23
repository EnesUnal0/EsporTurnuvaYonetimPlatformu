using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    // Bütün controller'ların ortak davranışları.
    // AutoValidateAntiforgeryToken: her POST isteğinde CSRF token kontrolü yapar.
    [AutoValidateAntiforgeryToken]
    public abstract class BaseController : Controller
    {
        protected string? CurrentUserId => User.GetUserId();

        protected bool IsAdmin => User.IsInRole("Admin");

        // Mesaj, yönlendirmeden sonra SweetAlert ile gösterilir
        // (bkz. Views/Shared/_Notifications.cshtml)
        protected void Notify(ServiceResult result)
        {
            TempData[result.Success ? "Success" : "Error"] = result.Message;
        }
    }
}
