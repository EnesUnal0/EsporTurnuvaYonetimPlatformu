namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetAsync();
    }
}
