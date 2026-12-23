using Microsoft.AspNetCore.Identity;

namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<TeamMember> _members;
        private readonly ITeamService _teams;
        private readonly ITournamentEntryService _entries;
        private readonly IMatchService _matches;

        public UserService(
            UserManager<ApplicationUser> userManager,
            IRepository<TeamMember> members,
            ITeamService teams,
            ITournamentEntryService entries,
            IMatchService matches)
        {
            _userManager = userManager;
            _members = members;
            _teams = teams;
            _entries = entries;
            _matches = matches;
        }

        public async Task<DataTableResponse> GetTableAsync(DataTableRequest request)
        {
            var query = _userManager.Users.AsNoTracking();
            int total = await query.CountAsync();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(u =>
                    (u.FullName != null && u.FullName.Contains(search))
                    || (u.Email != null && u.Email.Contains(search)));
            }

            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "email" => query.SortBy(u => u.Email, request.Descending),
                _ => query.SortBy(u => u.FullName, request.Descending)
            };

            var members = _members.Query();

            var rows = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.LockoutEnd,
                    TeamCount = members.Count(m => m.UserId == u.Id)
                })
                .ToListAsync();

            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            var adminIds = admins.Select(a => a.Id).ToHashSet();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows.Select(u => new
                {
                    u.Id,
                    FullName = u.FullName ?? "İsimsiz",
                    u.Email,
                    u.TeamCount,
                    IsAdmin = adminIds.Contains(u.Id),
                    IsLocked = u.LockoutEnd > DateTimeOffset.UtcNow
                })
            };
        }

        public async Task<ServiceResult> ToggleLockAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return ServiceResult.Fail("Kullanıcı bulunamadı.");

            if (await _userManager.IsInRoleAsync(user, "Admin"))
                return ServiceResult.Fail("Yönetici hesabı pasif yapılamaz.");

            bool isLocked = user.LockoutEnd > DateTimeOffset.UtcNow;

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(
                user, isLocked ? null : DateTimeOffset.UtcNow.AddYears(100));

            // Güvenlik damgası değişince açık oturumu da bir süre sonra düşer
            await _userManager.UpdateSecurityStampAsync(user);

            return ServiceResult.Ok(isLocked
                ? "Kullanıcı aktif yapıldı."
                : "Kullanıcı pasif yapıldı, artık giriş yapamaz.");
        }

        public async Task<ProfileViewModel?> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return null;

            return new ProfileViewModel
            {
                FullName = user.FullName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Teams = await _teams.GetUserTeamsAsync(userId),
                Entries = await _entries.GetUserEntriesAsync(userId),
                Matches = await _matches.GetUserMatchesAsync(userId, 10)
            };
        }

        public async Task<ServiceResult> UpdateProfileAsync(
            string userId, ProfileEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return ServiceResult.Fail("Kullanıcı bulunamadı.");

            user.FullName = model.FullName.Trim();
            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded
                ? ServiceResult.Ok("Profil güncellendi.")
                : ServiceResult.Fail("Profil güncellenemedi.");
        }
    }
}
