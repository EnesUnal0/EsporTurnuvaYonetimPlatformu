using Microsoft.AspNetCore.Mvc;

namespace Espor_Turnuva_Yönetim_Platformu.Areas.Admin.Controllers
{
    // Turnuva başvurularının incelenmesi
    public class ApplicationsController : AdminBaseController
    {
        private readonly ITournamentEntryService _entries;

        public ApplicationsController(ITournamentEntryService entries)
        {
            _entries = entries;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(
            DataTableRequest request, TournamentEntryStatus? status)
        {
            return Json(await _entries.GetTableAsync(request, status));
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            return ResultJson(await _entries.ApproveAsync(id, CurrentUserId!));
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            return ResultJson(await _entries.RejectAsync(id, CurrentUserId!));
        }
    }
}
