using Microsoft.AspNetCore.Identity;

namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class TeamService : ITeamService
    {
        private const int PageSize = 9;

        private readonly IRepository<Team> _teams;
        private readonly IRepository<TeamMember> _members;
        private readonly IRepository<TournamentEntry> _entries;
        private readonly IGameService _games;
        private readonly IFileService _files;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeamService(
            IRepository<Team> teams,
            IRepository<TeamMember> members,
            IRepository<TournamentEntry> entries,
            IGameService games,
            IFileService files,
            UserManager<ApplicationUser> userManager)
        {
            _teams = teams;
            _members = members;
            _entries = entries;
            _games = games;
            _files = files;
            _userManager = userManager;
        }

        // ---------- LİSTELEME ----------

        public async Task<TeamListViewModel> GetListAsync(
            string? search, int? gameId, int page)
        {
            var query = Filter(_teams.Query().AsNoTracking(), search, gameId);

            return new TeamListViewModel
            {
                Search = search,
                GameId = gameId,
                Games = await _games.GetSelectListAsync(onlyActive: false),
                Result = await ToCards(query.OrderBy(t => t.Name))
                    .ToPagedResultAsync(page, PageSize)
            };
        }

        public async Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, int? gameId)
        {
            int total = await _teams.Query().CountAsync();

            var query = Filter(_teams.Query().AsNoTracking(), request.Search, gameId);
            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "gameName" => query.SortBy(t => t.Game.Name, request.Descending),
                "memberCount" => query.SortBy(t => t.Members.Count, request.Descending),
                _ => query.SortBy(t => t.Name, request.Descending)
            };

            var rows = await ToCards(query.Skip(request.Skip).Take(request.Take))
                .ToListAsync();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows
            };
        }

        public async Task<List<TeamCardViewModel>> GetUserTeamsAsync(string userId)
        {
            var query = _teams.Query()
                .AsNoTracking()
                .Where(t => t.Members.Any(m => m.UserId == userId))
                .OrderBy(t => t.Name);

            return await ToCards(query).ToListAsync();
        }

        public async Task<TeamDetailsViewModel?> GetDetailsAsync(
            int id, string? userId, bool isAdmin)
        {
            var team = await _teams.Query()
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TeamDetailsViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Tag = t.Tag,
                    LogoUrl = t.LogoUrl,
                    GameName = t.Game.Name,
                    CreatedAt = t.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (team == null)
                return null;

            team.Members = await _members.Query()
                .AsNoTracking()
                .Where(m => m.TeamId == id)
                .OrderBy(m => m.Role)
                .ThenBy(m => m.JoinedAt)
                .Select(m => new TeamMemberViewModel
                {
                    Id = m.Id,
                    UserId = m.UserId,
                    FullName = m.User.FullName ?? "İsimsiz oyuncu",
                    Role = m.Role,
                    JoinedAt = m.JoinedAt
                })
                .ToListAsync();

            team.Entries = await _entries.Query()
                .AsNoTracking()
                .Where(e => e.TeamId == id
                    && e.Status == TournamentEntryStatus.Approved)
                .OrderByDescending(e => e.Tournament.StartAt)
                .Select(e => new EntryViewModel
                {
                    Id = e.Id,
                    TournamentId = e.TournamentId,
                    TournamentName = e.Tournament.Name,
                    TournamentStatus = e.Tournament.Status,
                    TeamName = team.Name,
                    Status = e.Status,
                    AppliedAt = e.AppliedAt
                })
                .ToListAsync();

            team.RosterLocked = await IsRosterLockedAsync(id);
            team.CanManage = isAdmin || team.Members.Any(
                m => m.UserId == userId && m.Role == TeamMemberRole.Captain);

            return team;
        }

        // ---------- YETKİ ----------

        public async Task<bool> CanManageAsync(int teamId, string userId, bool isAdmin)
        {
            return isAdmin || await _members.Query().AnyAsync(
                m => m.TeamId == teamId
                    && m.UserId == userId
                    && m.Role == TeamMemberRole.Captain);
        }

        // ---------- EKLEME / GÜNCELLEME / SİLME ----------

        public async Task<TeamFormViewModel?> GetFormAsync(int id)
        {
            var team = await _teams.GetByIdAsync(id);

            if (team == null)
                return null;

            return new TeamFormViewModel
            {
                Id = team.Id,
                Name = team.Name,
                Tag = team.Tag,
                GameId = team.GameId,
                CurrentLogoUrl = team.LogoUrl
            };
        }

        public async Task<ServiceResult> CreateAsync(
            TeamFormViewModel model, string userId)
        {
            int gameId = model.GameId ?? 0;
            var game = await _games.GetDetailsAsync(gameId);

            if (game == null || !game.IsActive)
                return ServiceResult.Fail("Seçilen oyun kullanılamıyor.");

            if (await HasTeamInGameAsync(userId, gameId))
                return ServiceResult.Fail($"{game.Name} oyununda zaten bir takımınız var.");

            var error = await CheckAsync(model, gameId);

            if (error != null)
                return ServiceResult.Fail(error);

            var team = new Team
            {
                Name = model.Name.Trim(),
                Tag = model.Tag?.Trim(),
                GameId = gameId,
                CreatedByUserId = userId
            };

            // Takımı kuran kişi otomatik olarak kaptan olur
            team.Members.Add(new TeamMember
            {
                UserId = userId,
                Role = TeamMemberRole.Captain
            });

            if (model.LogoFile != null)
            {
                team.LogoUrl = await _files.SaveImageAsync(model.LogoFile, "teams");
            }

            await _teams.AddAsync(team);
            await _teams.SaveChangesAsync();

            return ServiceResult.Ok("Takım oluşturuldu.", team.Id);
        }

        public async Task<ServiceResult> UpdateAsync(TeamFormViewModel model)
        {
            var team = await _teams.GetByIdAsync(model.Id);

            if (team == null)
                return ServiceResult.Fail("Takım bulunamadı.");

            // Takımın oyunu sonradan değiştirilemez, bu yüzden team.GameId kullanılır
            var error = await CheckAsync(model, team.GameId);

            if (error != null)
                return ServiceResult.Fail(error);

            var oldLogo = team.LogoUrl;

            team.Name = model.Name.Trim();
            team.Tag = model.Tag?.Trim();

            if (model.LogoFile != null)
            {
                team.LogoUrl = await _files.SaveImageAsync(model.LogoFile, "teams");
            }

            await _teams.SaveChangesAsync();

            if (model.LogoFile != null)
            {
                _files.DeleteImage(oldLogo);
            }

            return ServiceResult.Ok("Takım güncellendi.", team.Id);
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var team = await _teams.GetByIdAsync(id);

            if (team == null)
                return ServiceResult.Fail("Takım bulunamadı.");

            if (await _entries.Query().AnyAsync(e => e.TeamId == id))
                return ServiceResult.Fail(
                    "Turnuva başvurusu olan takım silinemez. Turnuva geçmişi korunmalıdır.");

            // Üyelikler, DbContext'teki Cascade ayarı sayesinde birlikte silinir
            _teams.Remove(team);
            await _teams.SaveChangesAsync();
            _files.DeleteImage(team.LogoUrl);

            return ServiceResult.Ok("Takım silindi.");
        }

        // ---------- KADRO ----------

        public async Task<ServiceResult> AddMemberAsync(int teamId, string? email)
        {
            var team = await _teams.GetByIdAsync(teamId);

            if (team == null)
                return ServiceResult.Fail("Takım bulunamadı.");

            if (await IsRosterLockedAsync(teamId))
                return ServiceResult.Fail("Aktif turnuva başvurusu varken kadro değiştirilemez.");

            if (string.IsNullOrWhiteSpace(email))
                return ServiceResult.Fail("Oyuncunun e-posta adresini girin.");

            var user = await _userManager.FindByEmailAsync(email.Trim());

            if (user == null)
                return ServiceResult.Fail(
                    "Bu e-postayla kayıtlı kullanıcı yok. Oyuncu önce siteye kayıt olmalı.");

            if (await HasTeamInGameAsync(user.Id, team.GameId))
                return ServiceResult.Fail("Bu oyuncunun aynı oyunda zaten bir takımı var.");

            await _members.AddAsync(new TeamMember
            {
                TeamId = teamId,
                UserId = user.Id,
                Role = TeamMemberRole.Member
            });
            await _members.SaveChangesAsync();

            return ServiceResult.Ok("Oyuncu takıma eklendi.");
        }

        public async Task<ServiceResult> RemoveMemberAsync(int teamId, int memberId)
        {
            var member = await FindMemberAsync(teamId, memberId);

            if (member == null)
                return ServiceResult.Fail("Oyuncu bu takımda bulunamadı.");

            if (await IsRosterLockedAsync(teamId))
                return ServiceResult.Fail("Aktif turnuva başvurusu varken kadro değiştirilemez.");

            if (member.Role == TeamMemberRole.Captain)
                return ServiceResult.Fail("Kaptan çıkarılamaz. Önce kaptanlığı devredin.");

            _members.Remove(member);
            await _members.SaveChangesAsync();

            return ServiceResult.Ok("Oyuncu takımdan çıkarıldı.");
        }

        public async Task<ServiceResult> MakeCaptainAsync(int teamId, int memberId)
        {
            var newCaptain = await FindMemberAsync(teamId, memberId);

            if (newCaptain == null)
                return ServiceResult.Fail("Oyuncu bu takımda bulunamadı.");

            var oldCaptains = await _members.Query()
                .Where(m => m.TeamId == teamId && m.Role == TeamMemberRole.Captain)
                .ToListAsync();

            foreach (var captain in oldCaptains)
            {
                captain.Role = TeamMemberRole.Member;
            }

            newCaptain.Role = TeamMemberRole.Captain;
            await _members.SaveChangesAsync();

            return ServiceResult.Ok("Kaptanlık devredildi.");
        }

        // ---------- YARDIMCI METOTLAR ----------

        private static IQueryable<Team> Filter(
            IQueryable<Team> query, string? search, int? gameId)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                query = query.Where(t =>
                    t.Name.Contains(text) || (t.Tag != null && t.Tag.Contains(text)));
            }

            if (gameId != null)
            {
                query = query.Where(t => t.GameId == gameId);
            }

            return query;
        }

        private static IQueryable<TeamCardViewModel> ToCards(IQueryable<Team> query)
        {
            return query.Select(t => new TeamCardViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Tag = t.Tag,
                LogoUrl = t.LogoUrl,
                GameName = t.Game.Name,
                MemberCount = t.Members.Count
            });
        }

        private async Task<TeamMember?> FindMemberAsync(int teamId, int memberId)
        {
            return await _members.Query()
                .FirstOrDefaultAsync(m => m.Id == memberId && m.TeamId == teamId);
        }

        // Bir oyuncu aynı oyunda yalnızca bir takımda oynayabilir
        private async Task<bool> HasTeamInGameAsync(string userId, int gameId)
        {
            return await _members.Query().AnyAsync(
                m => m.UserId == userId && m.Team.GameId == gameId);
        }

        private async Task<bool> IsRosterLockedAsync(int teamId)
        {
            return await _entries.Query().AnyAsync(e =>
                e.TeamId == teamId
                && (e.Status == TournamentEntryStatus.Pending
                    || e.Status == TournamentEntryStatus.Approved)
                && (e.Tournament.Status == TournamentStatus.Open
                    || e.Tournament.Status == TournamentStatus.InProgress));
        }

        private async Task<string?> CheckAsync(TeamFormViewModel model, int gameId)
        {
            var name = model.Name.Trim();

            if (await _teams.Query().AnyAsync(
                t => t.Name == name && t.GameId == gameId && t.Id != model.Id))
            {
                return "Bu oyunda aynı isimde bir takım var.";
            }

            return model.LogoFile == null
                ? null
                : await _files.ValidateImageAsync(model.LogoFile);
        }
    }
}
