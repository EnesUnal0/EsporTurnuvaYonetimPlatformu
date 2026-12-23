namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IWorldMatchService
    {
        // Profesyonel maçları PandaScore servisinden getirir
        Task<WorldMatchListViewModel> GetListAsync(string? game, string? tab, int page);
    }
}
