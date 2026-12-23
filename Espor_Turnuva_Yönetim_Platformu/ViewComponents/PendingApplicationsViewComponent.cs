using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.ViewComponents
{
    // VIEW COMPONENT
    // Admin menüsünde bekleyen başvuru sayısını rozet olarak gösterir.
    // Görünümü: Views/Shared/Components/PendingApplications/Default.cshtml
    public class PendingApplicationsViewComponent : ViewComponent
    {
        private readonly ITournamentEntryService _entries;

        public PendingApplicationsViewComponent(ITournamentEntryService entries)
        {
            _entries = entries;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _entries.GetPendingCountAsync());
        }
    }
}
