namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IGameService
    {
        Task<DataTableResponse> GetTableAsync(DataTableRequest request, bool? isActive);

        Task<List<SelectListItem>> GetSelectListAsync(bool onlyActive);

        Task<GameDetailsViewModel?> GetDetailsAsync(int id);

        Task<GameFormViewModel?> GetFormAsync(int id);

        Task<ServiceResult> CreateAsync(GameFormViewModel model);

        Task<ServiceResult> UpdateAsync(GameFormViewModel model);

        Task<ServiceResult> DeleteAsync(int id);
    }
}
