using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.ViewComponents
{
    // VIEW COMPONENT
    // Yaklaşan maçları veya son sonuçları listeler.
    // Görünümü: Views/Shared/Components/MatchList/Default.cshtml
    public class MatchListViewComponent : ViewComponent
    {
        private readonly IMatchService _matches;

        public MatchListViewComponent(IMatchService matches)
        {
            _matches = matches;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool results, int count)
        {
            return View(await _matches.GetLatestAsync(results, count));
        }
    }
}
