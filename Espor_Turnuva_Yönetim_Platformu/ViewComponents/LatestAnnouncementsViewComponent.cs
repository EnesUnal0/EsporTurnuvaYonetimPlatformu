using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.ViewComponents
{
    // VIEW COMPONENT
    // Ana sayfada genel duyuruları, turnuva sayfasında o turnuvanın duyurularını gösterir.
    // Görünümü: Views/Shared/Components/LatestAnnouncements/Default.cshtml
    public class LatestAnnouncementsViewComponent : ViewComponent
    {
        private readonly IAnnouncementService _announcements;

        public LatestAnnouncementsViewComponent(IAnnouncementService announcements)
        {
            _announcements = announcements;
        }

        public async Task<IViewComponentResult> InvokeAsync(
            int count, int? tournamentId = null)
        {
            return View(await _announcements.GetLatestAsync(count, tournamentId));
        }
    }
}
