namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IMatchService
    {
        Task<MatchListViewModel> GetListAsync(bool results, int page);

        Task<List<MatchCardViewModel>> GetLatestAsync(bool results, int count);

        Task<MatchCardViewModel?> GetFeaturedAsync();

        Task<List<MatchCardViewModel>> GetUserMatchesAsync(string userId, int count);

        Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, MatchStatus? status);

        Task<MatchCardViewModel?> GetCardAsync(int id);

        Task<MatchFormViewModel?> GetFormAsync(int id);

        // Turnuvayı başlatır ve ilk turun maçlarını oluşturur
        Task<ServiceResult> StartTournamentAsync(int tournamentId, string adminId);

        Task<ServiceResult> UpdateAsync(MatchFormViewModel model);
    }
}
