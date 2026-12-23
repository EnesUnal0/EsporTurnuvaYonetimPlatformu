using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Controllers
{
    public class AnnouncementsController : BaseController
    {
        private readonly IAnnouncementService _announcements;

        public AnnouncementsController(IAnnouncementService announcements)
        {
            _announcements = announcements;
        }

        public async Task<IActionResult> Index(int p = 1)
        {
            return View(await _announcements.GetListAsync(p));
        }

        public async Task<IActionResult> Details(int id)
        {
            var model = await _announcements.GetPublishedAsync(id);

            return model == null ? NotFound() : View(model);
        }
    }
}
