namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class TournamentService : ITournamentService
    {
        private const int PageSize = 6;

        private readonly IRepository<Tournament> _tournaments;
        private readonly IRepository<TournamentEntry> _entries;
        private readonly IRepository<Match> _matches;
        private readonly IRepository<TeamMember> _members;
        private readonly IGameService _games;

        public TournamentService(
            IRepository<Tournament> tournaments,
            IRepository<TournamentEntry> entries,
            IRepository<Match> matches,
            IRepository<TeamMember> members,
            IGameService games)
        {
            _tournaments = tournaments;
            _entries = entries;
            _matches = matches;
            _members = members;
            _games = games;
        }

        // ---------- LİSTELEME ----------

        public async Task<TournamentListViewModel> GetListAsync(
            string? search, int? gameId, TournamentStatus? status, int page)
        {
            // Taslak turnuvalar ziyaretçilere gösterilmez
            var query = _tournaments.Query()
                .AsNoTracking()
                .Where(t => t.Status != TournamentStatus.Draft);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                query = query.Where(t => t.Name.Contains(text));
            }

            if (gameId != null)
            {
                query = query.Where(t => t.GameId == gameId);
            }

            if (status != null)
            {
                query = query.Where(t => t.Status == status);
            }

            return new TournamentListViewModel
            {
                Search = search,
                GameId = gameId,
                Status = status,
                Games = await _games.GetSelectListAsync(onlyActive: false),
                Statuses = Enum.GetValues<TournamentStatus>()
                    .Where(s => s != TournamentStatus.Draft)
                    .Select(s => new SelectListItem(s.GetText(), ((int)s).ToString()))
                    .ToList(),
                Result = await ToCards(query
                        .OrderBy(t => t.Status)
                        .ThenBy(t => t.StartAt))
                    .ToPagedResultAsync(page, PageSize)
            };
        }

        public async Task<List<TournamentCardViewModel>> GetHomeListAsync(int count)
        {
            var query = _tournaments.Query()
                .AsNoTracking()
                .Where(t => t.Status == TournamentStatus.Open
                    || t.Status == TournamentStatus.InProgress)
                .OrderBy(t => t.Status)
                .ThenBy(t => t.StartAt)
                .Take(count);

            return await ToCards(query).ToListAsync();
        }

        public async Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, TournamentStatus? status)
        {
            var query = _tournaments.Query().AsNoTracking();
            int total = await query.CountAsync();

            if (status != null)
            {
                query = query.Where(t => t.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(t =>
                    t.Name.Contains(search) || t.Game.Name.Contains(search));
            }

            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "name" => query.SortBy(t => t.Name, request.Descending),
                "gameName" => query.SortBy(t => t.Game.Name, request.Descending),
                "status" => query.SortBy(t => t.Status, request.Descending),
                _ => query.SortBy(t => t.StartAt, request.Descending)
            };

            var cards = await ToCards(query.Skip(request.Skip).Take(request.Take))
                .ToListAsync();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = cards.Select(t => new
                {
                    t.Id,
                    t.Name,
                    t.GameName,
                    StartAt = t.StartAt.ToString("dd.MM.yyyy HH:mm"),
                    Entries = $"{t.ApprovedCount} / {t.MaxEntries}",
                    StatusText = t.Status.GetText(),
                    StatusClass = t.Status.GetBadgeClass()
                })
            };
        }

        public async Task<List<SelectListItem>> GetSelectListAsync()
        {
            return await _tournaments.Query()
                .Where(t => t.Status != TournamentStatus.Cancelled)
                .OrderByDescending(t => t.StartAt)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
                .ToListAsync();
        }

        // ---------- DETAY ----------

        public async Task<TournamentDetailsViewModel?> GetDetailsAsync(
            int id, string? userId, bool includeDraft)
        {
            var model = await _tournaments.Query()
                .AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TournamentDetailsViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    GameId = t.GameId,
                    GameName = t.Game.Name,
                    GameImageUrl = t.Game.ImageUrl,
                    Description = t.Description,
                    Format = t.Format,
                    StartAt = t.StartAt,
                    Status = t.Status,
                    MinTeamSize = t.MinTeamSize,
                    MaxTeamSize = t.MaxTeamSize,
                    MaxEntries = t.MaxEntries,
                    ApprovedCount = t.Entries.Count(
                        e => e.Status == TournamentEntryStatus.Approved),
                    PendingCount = t.Entries.Count(
                        e => e.Status == TournamentEntryStatus.Pending)
                })
                .FirstOrDefaultAsync();

            if (model == null)
                return null;

            if (model.Status == TournamentStatus.Draft && !includeDraft)
                return null;

            model.Teams = await _entries.Query()
                .AsNoTracking()
                .Where(e => e.TournamentId == id
                    && e.TeamId != null
                    && e.Status == TournamentEntryStatus.Approved)
                .OrderBy(e => e.Team!.Name)
                .Select(e => new TeamCardViewModel
                {
                    Id = e.Team!.Id,
                    Name = e.Team!.Name,
                    Tag = e.Team!.Tag,
                    LogoUrl = e.Team!.LogoUrl,
                    GameName = e.Team!.Game.Name,
                    MemberCount = e.Team!.Members.Count
                })
                .ToListAsync();

            var matches = await _matches.Query()
                .AsNoTracking()
                .Where(m => m.TournamentId == id)
                .OrderBy(m => m.Round)
                .ThenBy(m => m.Id)
                .Select(MatchCardViewModel.FromMatch)
                .ToListAsync();

            model.Rounds = matches
                .GroupBy(m => m.Round)
                .Select(g => new BracketRoundViewModel
                {
                    Name = g.First().RoundName,
                    Matches = g.ToList()
                })
                .ToList();

            if (model.Status == TournamentStatus.Completed && matches.Count > 0)
            {
                var final = matches[matches.Count - 1];
                model.ChampionName = final.TeamAWon ? final.TeamAName : final.TeamBName;
            }

            if (userId != null)
            {
                await AddUserInfoAsync(model, userId);
            }

            return model;
        }

        // Kullanıcının başvurabileceği takımlar ve mevcut başvuruları
        private async Task AddUserInfoAsync(
            TournamentDetailsViewModel model, string userId)
        {
            int id = model.Id;
            int gameId = model.GameId;

            model.MyTeams = await _members.Query()
                .Where(m => m.UserId == userId
                    && m.Role == TeamMemberRole.Captain
                    && m.Team.GameId == gameId
                    && !m.Team.TournamentEntries.Any(e =>
                        e.TournamentId == id
                        && e.Status != TournamentEntryStatus.Withdrawn))
                .Select(m => new SelectListItem
                {
                    Value = m.TeamId.ToString(),
                    Text = m.Team.Name
                })
                .ToListAsync();

            model.MyEntries = await _entries.Query()
                .AsNoTracking()
                .Where(e => e.TournamentId == id
                    && e.Team != null
                    && e.Team.Members.Any(m =>
                        m.UserId == userId && m.Role == TeamMemberRole.Captain))
                .Select(e => new EntryViewModel
                {
                    Id = e.Id,
                    TournamentId = e.TournamentId,
                    TournamentName = e.Tournament.Name,
                    TournamentStatus = e.Tournament.Status,
                    TeamName = e.Team!.Name,
                    Status = e.Status,
                    AppliedAt = e.AppliedAt
                })
                .ToListAsync();
        }

        // ---------- EKLEME / GÜNCELLEME ----------

        public async Task<TournamentFormViewModel?> GetFormAsync(int id)
        {
            var tournament = await _tournaments.GetByIdAsync(id);

            if (tournament == null)
                return null;

            return new TournamentFormViewModel
            {
                Id = tournament.Id,
                Name = tournament.Name,
                GameId = tournament.GameId,
                Description = tournament.Description,
                MinTeamSize = tournament.MinTeamSize,
                MaxTeamSize = tournament.MaxTeamSize,
                MaxEntries = tournament.MaxEntries,
                StartAt = tournament.StartAt
            };
        }

        public async Task<ServiceResult> CreateAsync(
            TournamentFormViewModel model, string userId)
        {
            var game = await _games.GetDetailsAsync(model.GameId ?? 0);

            if (game == null || !game.IsActive)
                return ServiceResult.Fail("Seçilen oyun kullanılamıyor.");

            var tournament = new Tournament
            {
                CreatedByUserId = userId,
                GameId = game.Id,
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                ParticipationType = TournamentParticipationType.Team,
                Format = TournamentFormat.SingleElimination,
                MinTeamSize = model.MinTeamSize,
                MaxTeamSize = model.MaxTeamSize,
                MaxEntries = model.MaxEntries ?? 8,
                StartAt = model.StartAt ?? TurkeyTime.Now,
                Status = TournamentStatus.Draft
            };

            await _tournaments.AddAsync(tournament);
            await _tournaments.SaveChangesAsync();

            return ServiceResult.Ok(
                "Turnuva taslak olarak kaydedildi. Başvuru almak için yayına alın.",
                tournament.Id);
        }

        public async Task<ServiceResult> UpdateAsync(TournamentFormViewModel model)
        {
            var tournament = await _tournaments.GetByIdAsync(model.Id);

            if (tournament == null)
                return ServiceResult.Fail("Turnuva bulunamadı.");

            if (tournament.Status != TournamentStatus.Draft
                && tournament.Status != TournamentStatus.Open)
                return ServiceResult.Fail("Başlamış veya bitmiş turnuva düzenlenemez.");

            if (await _games.GetDetailsAsync(model.GameId ?? 0) == null)
                return ServiceResult.Fail("Seçilen oyun bulunamadı.");

            // Başvurmuş takımların koşulları sonradan değişmemeli
            bool hasEntries = await _entries.Query()
                .AnyAsync(e => e.TournamentId == model.Id);

            bool rulesChanged = tournament.GameId != model.GameId
                || tournament.MinTeamSize != model.MinTeamSize
                || tournament.MaxTeamSize != model.MaxTeamSize;

            if (hasEntries && rulesChanged)
                return ServiceResult.Fail(
                    "Başvuru alınmış turnuvada oyun ve oyuncu sayısı değiştirilemez.");

            int approvedCount = await _entries.Query().CountAsync(
                e => e.TournamentId == model.Id
                    && e.Status == TournamentEntryStatus.Approved);

            if (model.MaxEntries < approvedCount)
                return ServiceResult.Fail(
                    $"Kontenjan, onaylı takım sayısından ({approvedCount}) az olamaz.");

            tournament.Name = model.Name.Trim();
            tournament.Description = model.Description?.Trim();
            tournament.GameId = model.GameId ?? tournament.GameId;
            tournament.MinTeamSize = model.MinTeamSize;
            tournament.MaxTeamSize = model.MaxTeamSize;
            tournament.MaxEntries = model.MaxEntries ?? tournament.MaxEntries;
            tournament.StartAt = model.StartAt ?? tournament.StartAt;

            await _tournaments.SaveChangesAsync();

            return ServiceResult.Ok("Turnuva güncellendi.", tournament.Id);
        }

        // ---------- DURUM DEĞİŞİKLİKLERİ ----------

        public async Task<ServiceResult> PublishAsync(int id)
        {
            var tournament = await _tournaments.GetByIdAsync(id);

            if (tournament == null)
                return ServiceResult.Fail("Turnuva bulunamadı.");

            if (tournament.Status != TournamentStatus.Draft)
                return ServiceResult.Fail("Yalnızca taslak turnuva yayına alınabilir.");

            tournament.Status = TournamentStatus.Open;
            await _tournaments.SaveChangesAsync();

            return ServiceResult.Ok("Turnuva yayına alındı, başvurular açıldı.");
        }

        public async Task<ServiceResult> CancelAsync(int id)
        {
            var tournament = await _tournaments.Query()
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tournament == null)
                return ServiceResult.Fail("Turnuva bulunamadı.");

            if (tournament.Status == TournamentStatus.Completed
                || tournament.Status == TournamentStatus.Cancelled)
                return ServiceResult.Fail("Bu turnuva iptal edilemez.");

            tournament.Status = TournamentStatus.Cancelled;

            foreach (var match in tournament.Matches)
            {
                if (match.Status != MatchStatus.Completed)
                {
                    match.Status = MatchStatus.Cancelled;
                }
            }

            await _tournaments.SaveChangesAsync();

            return ServiceResult.Ok("Turnuva iptal edildi.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var tournament = await _tournaments.GetByIdAsync(id);

            if (tournament == null)
                return ServiceResult.Fail("Turnuva bulunamadı.");

            if (await _entries.Query().AnyAsync(e => e.TournamentId == id))
                return ServiceResult.Fail(
                    "Başvurusu olan turnuva silinemez. Bunun yerine iptal edebilirsiniz.");

            _tournaments.Remove(tournament);
            await _tournaments.SaveChangesAsync();

            return ServiceResult.Ok("Turnuva silindi.");
        }

        private static IQueryable<TournamentCardViewModel> ToCards(
            IQueryable<Tournament> query)
        {
            return query.Select(t => new TournamentCardViewModel
            {
                Id = t.Id,
                Name = t.Name,
                GameName = t.Game.Name,
                GameImageUrl = t.Game.ImageUrl,
                StartAt = t.StartAt,
                Status = t.Status,
                MinTeamSize = t.MinTeamSize,
                MaxTeamSize = t.MaxTeamSize,
                MaxEntries = t.MaxEntries,
                ApprovedCount = t.Entries.Count(
                    e => e.Status == TournamentEntryStatus.Approved)
            });
        }
    }
}
