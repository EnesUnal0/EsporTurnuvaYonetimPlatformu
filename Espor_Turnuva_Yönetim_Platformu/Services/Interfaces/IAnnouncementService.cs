namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IAnnouncementService
    {
        Task<PagedResult<AnnouncementViewModel>> GetListAsync(int page);

        Task<List<AnnouncementViewModel>> GetLatestAsync(int count, int? tournamentId);

        Task<AnnouncementViewModel?> GetPublishedAsync(int id);

        Task<DataTableResponse> GetTableAsync(DataTableRequest request);

        Task<AnnouncementFormViewModel?> GetFormAsync(int id);

        Task<ServiceResult> CreateAsync(AnnouncementFormViewModel model, string userId);

        Task<ServiceResult> UpdateAsync(AnnouncementFormViewModel model);

        Task<ServiceResult> TogglePublishAsync(int id);

        Task<ServiceResult> DeleteAsync(int id);
    }
}
