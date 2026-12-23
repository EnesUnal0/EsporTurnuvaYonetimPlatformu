namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface ITeamService
    {
        Task<TeamListViewModel> GetListAsync(string? search, int? gameId, int page);

        Task<DataTableResponse> GetTableAsync(DataTableRequest request, int? gameId);

        Task<TeamDetailsViewModel?> GetDetailsAsync(int id, string? userId, bool isAdmin);

        Task<List<TeamCardViewModel>> GetUserTeamsAsync(string userId);

        Task<TeamFormViewModel?> GetFormAsync(int id);

        // Takımın kaptanı veya Admin mi?
        Task<bool> CanManageAsync(int teamId, string userId, bool isAdmin);

        Task<ServiceResult> CreateAsync(TeamFormViewModel model, string userId);

        Task<ServiceResult> UpdateAsync(TeamFormViewModel model);

        Task<ServiceResult> DeleteAsync(int id);

        Task<ServiceResult> AddMemberAsync(int teamId, string? email);

        Task<ServiceResult> RemoveMemberAsync(int teamId, int memberId);

        Task<ServiceResult> MakeCaptainAsync(int teamId, int memberId);
    }
}
