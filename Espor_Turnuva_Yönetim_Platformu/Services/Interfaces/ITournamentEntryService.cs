namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface ITournamentEntryService
    {
        Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, TournamentEntryStatus? status);

        Task<List<EntryViewModel>> GetPendingAsync(int count);

        Task<int> GetPendingCountAsync();

        Task<List<EntryViewModel>> GetUserEntriesAsync(string userId);

        Task<ServiceResult> ApplyAsync(int tournamentId, int teamId, string userId);

        Task<ServiceResult> WithdrawAsync(int entryId, string userId);

        Task<ServiceResult> ApproveAsync(int entryId, string adminId);

        Task<ServiceResult> RejectAsync(int entryId, string adminId);
    }
}
