namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IFileService
    {
        // Dosya geçerliyse null, değilse hata mesajı döner
        Task<string?> ValidateImageAsync(IFormFile file);

        // Resmi wwwroot/uploads/{folder} içine kaydeder ve adresini döner
        Task<string> SaveImageAsync(IFormFile file, string folder);

        void DeleteImage(string? url);
    }
}
