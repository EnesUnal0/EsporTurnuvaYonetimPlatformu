namespace Espor_Turnuva_Yönetim_Platformu.Services.Interfaces
{
    public interface IUserService
    {
        Task<DataTableResponse> GetTableAsync(DataTableRequest request);

        Task<ServiceResult> ToggleLockAsync(string id);

        Task<ProfileViewModel?> GetProfileAsync(string userId);

        Task<ServiceResult> UpdateProfileAsync(string userId, ProfileEditViewModel model);
    }
}
