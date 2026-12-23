namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface ITournamentService
    {
        Task<TournamentListViewModel> GetListAsync(
            string? search, int? gameId, TournamentStatus? status, int page);

        Task<List<TournamentCardViewModel>> GetHomeListAsync(int count);

        Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, TournamentStatus? status);

        Task<TournamentDetailsViewModel?> GetDetailsAsync(
            int id, string? userId, bool includeDraft);

        Task<List<SelectListItem>> GetSelectListAsync();

        Task<TournamentFormViewModel?> GetFormAsync(int id);

        Task<ServiceResult> CreateAsync(TournamentFormViewModel model, string userId);

        Task<ServiceResult> UpdateAsync(TournamentFormViewModel model);

        Task<ServiceResult> PublishAsync(int id);

        Task<ServiceResult> CancelAsync(int id);

        Task<ServiceResult> DeleteAsync(int id);
    }
}
