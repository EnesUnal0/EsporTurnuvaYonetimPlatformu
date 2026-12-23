namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    // Turnuva başvurularının bütün iş kuralları burada
    public class TournamentEntryService : ITournamentEntryService
    {
        private readonly IRepository<TournamentEntry> _entries;
        private readonly IRepository<Tournament> _tournaments;
        private readonly IRepository<Team> _teams;

        public TournamentEntryService(
            IRepository<TournamentEntry> entries,
            IRepository<Tournament> tournaments,
            IRepository<Team> teams)
        {
            _entries = entries;
            _tournaments = tournaments;
            _teams = teams;
        }

        // ---------- LİSTELEME ----------

        public async Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, TournamentEntryStatus? status)
        {
            var query = _entries.Query().AsNoTracking().Where(e => e.TeamId != null);
            int total = await query.CountAsync();

            if (status != null)
            {
                query = query.Where(e => e.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(e =>
                    e.Tournament.Name.Contains(search) || e.Team!.Name.Contains(search));
            }

            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "tournamentName" => query.SortBy(e => e.Tournament.Name, request.Descending),
                "teamName" => query.SortBy(e => e.Team!.Name, request.Descending),
                "status" => query.SortBy(e => e.Status, request.Descending),
                _ => query.SortBy(e => e.AppliedAt, request.Descending)
            };

            var rows = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(e => new
                {
                    e.Id,
                    e.TeamId,
                    TeamName = e.Team!.Name,
                    MemberCount = e.Team!.Members.Count,
                    e.TournamentId,
                    TournamentName = e.Tournament.Name,
                    TournamentStatus = e.Tournament.Status,
                    e.AppliedAt,
                    e.Status
                })
                .ToListAsync();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows.Select(e => new
                {
                    e.Id,
                    e.TeamId,
                    e.TeamName,
                    e.MemberCount,
                    e.TournamentId,
                    e.TournamentName,
                    AppliedAt = TurkeyTime.FromUtc(e.AppliedAt).ToString("dd.MM.yyyy HH:mm"),
                    StatusText = e.Status.GetText(),
                    StatusClass = e.Status.GetBadgeClass(),
                    CanReview = e.Status == TournamentEntryStatus.Pending
                        && e.TournamentStatus == TournamentStatus.Open
                })
            };
        }

        public async Task<List<EntryViewModel>> GetPendingAsync(int count)
        {
            return await ToViewModel(PendingQuery()
                    .OrderBy(e => e.AppliedAt)
                    .Take(count))
                .ToListAsync();
        }

        public async Task<int> GetPendingCountAsync()
        {
            return await PendingQuery().CountAsync();
        }

        public async Task<List<EntryViewModel>> GetUserEntriesAsync(string userId)
        {
            return await ToViewModel(_entries.Query()
                    .AsNoTracking()
                    .Where(e => e.Team != null
                        && e.Team.Members.Any(m => m.UserId == userId))
                    .OrderByDescending(e => e.AppliedAt))
                .ToListAsync();
        }

        // ---------- BAŞVURU ----------

        public async Task<ServiceResult> ApplyAsync(
            int tournamentId, int teamId, string userId)
        {
            var tournament = await _tournaments.GetByIdAsync(tournamentId);

            // Kural 1: Turnuva başvuruya açık olmalı
            if (tournament == null || tournament.Status != TournamentStatus.Open)
                return ServiceResult.Fail("Bu turnuva başvuruya açık değil.");

            if (tournament.StartAt <= TurkeyTime.Now)
                return ServiceResult.Fail("Turnuvanın başvuru süresi doldu.");

            // Kural 2: Turnuva takım turnuvası olmalı
            if (tournament.ParticipationType != TournamentParticipationType.Team)
                return ServiceResult.Fail("Bu turnuvaya takımla başvurulamaz.");

            var team = await _teams.Query()
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.Id == teamId);

            // Kural 3: Başvuruyu yalnızca takımın kaptanı yapabilir
            bool isCaptain = team != null && team.Members.Any(
                m => m.UserId == userId && m.Role == TeamMemberRole.Captain);

            if (team == null || !isCaptain)
                return ServiceResult.Fail("Yalnızca kaptanı olduğunuz takımla başvurabilirsiniz.");

            // Kural 4: Takımın oyunu ile turnuvanın oyunu aynı olmalı
            if (team.GameId != tournament.GameId)
                return ServiceResult.Fail("Takımın oyunu turnuvanın oyunuyla aynı değil.");

            // Kural 5: Oyuncu sayısı sınırlar içinde olmalı
            int size = team.Members.Count;

            if (size < tournament.MinTeamSize || size > tournament.MaxTeamSize)
                return ServiceResult.Fail(
                    $"Takımda {tournament.MinTeamSize}-{tournament.MaxTeamSize} oyuncu olmalı. " +
                    $"Şu an {size} oyuncu var.");

            // Kural 6: Kontenjan dolmamış olmalı
            if (await IsFullAsync(tournament))
                return ServiceResult.Fail("Turnuvanın kontenjanı doldu.");

            // Kural 7: Aynı takım ikinci kez başvuramaz
            var entry = await _entries.Query().FirstOrDefaultAsync(
                e => e.TournamentId == tournamentId && e.TeamId == teamId);

            if (entry != null && entry.Status != TournamentEntryStatus.Withdrawn)
                return ServiceResult.Fail("Bu takım turnuvaya zaten başvurdu.");

            if (entry != null)
            {
                // Geri çekilmiş başvuruyu yeniden aç (tabloda takım başına tek satır olabilir)
                entry.Status = TournamentEntryStatus.Pending;
                entry.AppliedAt = DateTime.UtcNow;
                entry.ReviewedAt = null;
                entry.ReviewedByUserId = null;
            }
            else
            {
                await _entries.AddAsync(new TournamentEntry
                {
                    TournamentId = tournamentId,
                    TeamId = teamId
                });
            }

            await _entries.SaveChangesAsync();

            return ServiceResult.Ok("Başvurunuz alındı. Yönetici onayı bekleniyor.");
        }

        public async Task<ServiceResult> WithdrawAsync(int entryId, string userId)
        {
            // Sorguda kaptan kontrolü olduğu için başkasının başvurusu geri çekilemez
            var entry = await _entries.Query()
                .Include(e => e.Tournament)
                .FirstOrDefaultAsync(e => e.Id == entryId
                    && e.Team != null
                    && e.Team.Members.Any(m =>
                        m.UserId == userId && m.Role == TeamMemberRole.Captain));

            if (entry == null)
                return ServiceResult.Fail("Başvuru bulunamadı.");

            bool isActive = entry.Status == TournamentEntryStatus.Pending
                || entry.Status == TournamentEntryStatus.Approved;

            if (!isActive || entry.Tournament.Status != TournamentStatus.Open)
                return ServiceResult.Fail("Bu başvuru artık geri çekilemez.");

            entry.Status = TournamentEntryStatus.Withdrawn;
            await _entries.SaveChangesAsync();

            return ServiceResult.Ok("Başvuru geri çekildi.");
        }

        // ---------- ADMIN İNCELEMESİ ----------

        public async Task<ServiceResult> ApproveAsync(int entryId, string adminId)
        {
            var entry = await FindForReviewAsync(entryId);

            if (entry == null)
                return ServiceResult.Fail("İncelenebilecek bir başvuru bulunamadı.");

            if (await IsFullAsync(entry.Tournament))
                return ServiceResult.Fail("Kontenjan dolu, başvuru onaylanamadı.");

            await SaveReviewAsync(entry, TournamentEntryStatus.Approved, adminId);

            return ServiceResult.Ok("Başvuru onaylandı.");
        }

        public async Task<ServiceResult> RejectAsync(int entryId, string adminId)
        {
            var entry = await FindForReviewAsync(entryId);

            if (entry == null)
                return ServiceResult.Fail("İncelenebilecek bir başvuru bulunamadı.");

            await SaveReviewAsync(entry, TournamentEntryStatus.Rejected, adminId);

            return ServiceResult.Ok("Başvuru reddedildi.");
        }

        // ---------- YARDIMCI METOTLAR ----------

        private IQueryable<TournamentEntry> PendingQuery()
        {
            return _entries.Query()
                .AsNoTracking()
                .Where(e => e.TeamId != null
                    && e.Status == TournamentEntryStatus.Pending
                    && e.Tournament.Status == TournamentStatus.Open);
        }

        // Yalnızca bekleyen ve turnuvası henüz başlamamış başvurular incelenebilir
        private async Task<TournamentEntry?> FindForReviewAsync(int entryId)
        {
            return await _entries.Query()
                .Include(e => e.Tournament)
                .FirstOrDefaultAsync(e => e.Id == entryId
                    && e.Status == TournamentEntryStatus.Pending
                    && e.Tournament.Status == TournamentStatus.Open);
        }

        private async Task SaveReviewAsync(
            TournamentEntry entry, TournamentEntryStatus status, string adminId)
        {
            entry.Status = status;
            entry.ReviewedByUserId = adminId;
            entry.ReviewedAt = DateTime.UtcNow;

            await _entries.SaveChangesAsync();
        }

        private async Task<bool> IsFullAsync(Tournament tournament)
        {
            int approvedCount = await _entries.Query().CountAsync(
                e => e.TournamentId == tournament.Id
                    && e.Status == TournamentEntryStatus.Approved);

            return approvedCount >= tournament.MaxEntries;
        }

        private static IQueryable<EntryViewModel> ToViewModel(
            IQueryable<TournamentEntry> query)
        {
            return query.Select(e => new EntryViewModel
            {
                Id = e.Id,
                TournamentId = e.TournamentId,
                TournamentName = e.Tournament.Name,
                TournamentStatus = e.Tournament.Status,
                TeamName = e.Team!.Name,
                Status = e.Status,
                AppliedAt = e.AppliedAt
            });
        }
    }
}
