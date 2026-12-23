namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class MatchService : IMatchService
    {
        private const int PageSize = 10;

        private readonly IRepository<Match> _matches;
        private readonly IRepository<Tournament> _tournaments;

        public MatchService(
            IRepository<Match> matches,
            IRepository<Tournament> tournaments)
        {
            _matches = matches;
            _tournaments = tournaments;
        }

        // ---------- LİSTELEME ----------

        public async Task<MatchListViewModel> GetListAsync(bool results, int page)
        {
            return new MatchListViewModel
            {
                Results = results,
                Result = await PublicQuery(results)
                    .Select(MatchCardViewModel.FromMatch)
                    .ToPagedResultAsync(page, PageSize)
            };
        }

        public async Task<List<MatchCardViewModel>> GetLatestAsync(bool results, int count)
        {
            return await PublicQuery(results)
                .Take(count)
                .Select(MatchCardViewModel.FromMatch)
                .ToListAsync();
        }

        // Ana sayfanın üstündeki maç: önce oynanan/yaklaşan, yoksa son sonuç
        public async Task<MatchCardViewModel?> GetFeaturedAsync()
        {
            var upcoming = await GetLatestAsync(results: false, count: 1);

            if (upcoming.Count > 0)
                return upcoming[0];

            var results = await GetLatestAsync(results: true, count: 1);

            return results.FirstOrDefault();
        }

        public async Task<List<MatchCardViewModel>> GetUserMatchesAsync(
            string userId, int count)
        {
            return await _matches.Query()
                .AsNoTracking()
                .Where(m =>
                    m.ParticipantAEntry.Team!.Members.Any(x => x.UserId == userId)
                    || m.ParticipantBEntry.Team!.Members.Any(x => x.UserId == userId))
                .OrderByDescending(m => m.Id)
                .Take(count)
                .Select(MatchCardViewModel.FromMatch)
                .ToListAsync();
        }

        public async Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, MatchStatus? status)
        {
            var query = _matches.Query().AsNoTracking();
            int total = await query.CountAsync();

            if (status != null)
            {
                query = query.Where(m => m.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(m =>
                    m.Tournament.Name.Contains(search)
                    || m.ParticipantAEntry.Team!.Name.Contains(search)
                    || m.ParticipantBEntry.Team!.Name.Contains(search));
            }

            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "tournamentName" => query.SortBy(m => m.Tournament.Name, request.Descending),
                "scheduledAt" => query.SortBy(m => m.ScheduledAt, request.Descending),
                "status" => query.SortBy(m => m.Status, request.Descending),
                _ => query.SortBy(m => m.Id, request.Descending)
            };

            var cards = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(MatchCardViewModel.FromMatch)
                .ToListAsync();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = cards.Select(m => new
                {
                    m.Id,
                    m.TournamentName,
                    m.RoundName,
                    m.TeamAName,
                    m.TeamBName,
                    Score = m.HasScore ? $"{m.ScoreA} - {m.ScoreB}" : "-",
                    ScheduledAt = m.ScheduledAt?.ToString("dd.MM.yyyy HH:mm") ?? "Belli değil",
                    StatusText = m.Status.GetText(),
                    StatusClass = m.Status.GetBadgeClass()
                })
            };
        }

        public async Task<MatchCardViewModel?> GetCardAsync(int id)
        {
            return await _matches.Query()
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(MatchCardViewModel.FromMatch)
                .FirstOrDefaultAsync();
        }

        public async Task<MatchFormViewModel?> GetFormAsync(int id)
        {
            var card = await GetCardAsync(id);

            if (card == null)
                return null;

            return new MatchFormViewModel
            {
                Id = card.Id,
                Match = card,
                ScheduledAt = card.ScheduledAt,
                Status = card.Status,
                ScoreA = card.ScoreA,
                ScoreB = card.ScoreB
            };
        }

        // ---------- TURNUVAYI BAŞLATMA ----------

        public async Task<ServiceResult> StartTournamentAsync(
            int tournamentId, string adminId)
        {
            var tournament = await _tournaments.Query()
                .Include(t => t.Entries)
                .Include(t => t.Matches)
                .FirstOrDefaultAsync(t => t.Id == tournamentId);

            if (tournament == null)
                return ServiceResult.Fail("Turnuva bulunamadı.");

            if (tournament.Status != TournamentStatus.Open)
                return ServiceResult.Fail("Yalnızca başvuruya açık turnuva başlatılabilir.");

            // Onaylı takımları karıştır (kura)
            var teams = tournament.Entries
                .Where(e => e.Status == TournamentEntryStatus.Approved)
                .OrderBy(e => Random.Shared.Next())
                .ToList();

            if (teams.Count < 2)
                return ServiceResult.Fail("Turnuvayı başlatmak için en az 2 onaylı takım gerekir.");

            // Cevaplanmamış başvurular turnuva başlayınca reddedilir
            foreach (var entry in tournament.Entries)
            {
                if (entry.Status == TournamentEntryStatus.Pending)
                {
                    entry.Status = TournamentEntryStatus.Rejected;
                    entry.ReviewedByUserId = adminId;
                    entry.ReviewedAt = DateTime.UtcNow;
                }
            }

            // Takım sayısı 2, 4, 8, 16... değilse bazı takımlar ilk turu
            // maç yapmadan geçer (bay). Örnek: 6 takım -> 8'lik ağaç -> 2 bay.
            int bracketSize = 1;

            while (bracketSize < teams.Count)
            {
                bracketSize *= 2;
            }

            int byeCount = bracketSize - teams.Count;

            AddRound(tournament, teams.Skip(byeCount).ToList(), 1, tournament.StartAt);

            tournament.Status = TournamentStatus.InProgress;
            await _tournaments.SaveChangesAsync();

            return ServiceResult.Ok("Turnuva başladı, ilk turun maçları oluşturuldu.");
        }

        // ---------- MAÇ SONUCU ----------

        public async Task<ServiceResult> UpdateAsync(MatchFormViewModel model)
        {
            var match = await _matches.Query()
                .Include(m => m.Tournament).ThenInclude(t => t.Entries)
                .Include(m => m.Tournament).ThenInclude(t => t.Matches)
                .FirstOrDefaultAsync(m => m.Id == model.Id);

            if (match == null)
                return ServiceResult.Fail("Maç bulunamadı.");

            var tournament = match.Tournament;

            if (tournament.Status == TournamentStatus.Cancelled)
                return ServiceResult.Fail("İptal edilen turnuvanın maçı düzenlenemez.");

            if (tournament.Matches.Any(m => m.Round > match.Round))
                return ServiceResult.Fail(
                    "Sonraki tur oluşturulduğu için bu maçın sonucu değiştirilemez.");

            // Tek elemede her maçın kazananı olmalı, bu yüzden maç iptal edilemez
            if (model.Status == null || model.Status == MatchStatus.Cancelled)
                return ServiceResult.Fail("Geçerli bir maç durumu seçin.");

            int scoreA = model.ScoreA ?? 0;
            int scoreB = model.ScoreB ?? 0;

            if (model.Status == MatchStatus.Completed && scoreA == scoreB)
                return ServiceResult.Fail("Maç berabere bitemez.");

            match.ScheduledAt = model.ScheduledAt;
            match.Status = model.Status.Value;
            match.WinnerEntryId = null;

            if (match.Status == MatchStatus.Scheduled)
            {
                match.TeamAScore = 0;
                match.TeamBScore = 0;
            }
            else
            {
                match.TeamAScore = scoreA;
                match.TeamBScore = scoreB;
            }

            // Kazanan elle seçilmez, skordan hesaplanır
            if (match.Status == MatchStatus.Completed)
            {
                match.WinnerEntryId = scoreA > scoreB
                    ? match.ParticipantAEntryId
                    : match.ParticipantBEntryId;
            }

            var message = AdvanceTournament(tournament);

            await _matches.SaveChangesAsync();

            return ServiceResult.Ok(message);
        }

        // Turdaki bütün maçlar bittiyse kazananlarla sonraki turu oluşturur
        private static string AdvanceTournament(Tournament tournament)
        {
            int currentRound = tournament.Matches.Max(m => m.Round);

            bool roundFinished = tournament.Matches
                .Where(m => m.Round == currentRound)
                .All(m => m.Status == MatchStatus.Completed);

            if (!roundFinished)
            {
                tournament.Status = TournamentStatus.InProgress;
                return "Maç kaydedildi.";
            }

            var loserIds = tournament.Matches
                .Select(m => m.WinnerEntryId == m.ParticipantAEntryId
                    ? m.ParticipantBEntryId
                    : m.ParticipantAEntryId)
                .ToHashSet();

            // Elenmeyen takımlar: önce bay geçenler (hiç maçı yok -> 0),
            // sonra kazananlar maç sırasına göre
            var remaining = tournament.Entries
                .Where(e => e.Status == TournamentEntryStatus.Approved
                    && !loserIds.Contains(e.Id))
                .OrderBy(e => tournament.Matches
                    .Where(m => m.ParticipantAEntryId == e.Id
                        || m.ParticipantBEntryId == e.Id)
                    .Select(m => m.Id)
                    .DefaultIfEmpty(0)
                    .Max())
                .ToList();

            if (remaining.Count == 1)
            {
                tournament.Status = TournamentStatus.Completed;
                return "Final sonucu kaydedildi, turnuva tamamlandı.";
            }

            AddRound(tournament, remaining, currentRound + 1, null);

            return "Maç kaydedildi, sonraki turun maçları oluşturuldu.";
        }

        // Listedeki takımları sırayla ikişer ikişer eşleştirir
        private static void AddRound(
            Tournament tournament,
            List<TournamentEntry> teams,
            int round,
            DateTime? scheduledAt)
        {
            for (int i = 0; i + 1 < teams.Count; i += 2)
            {
                tournament.Matches.Add(new Match
                {
                    TournamentId = tournament.Id,
                    ParticipantAEntryId = teams[i].Id,
                    ParticipantBEntryId = teams[i + 1].Id,
                    Round = round,
                    ScheduledAt = scheduledAt,
                    Status = MatchStatus.Scheduled
                });
            }
        }

        private IQueryable<Match> PublicQuery(bool results)
        {
            var query = _matches.Query().AsNoTracking();

            if (results)
            {
                // Tarihe göre sıralamıyoruz: tarihi girilmemiş final en sona düşerdi.
                // Sonraki turlar sonradan oluştuğu için Id'si büyük olan maç daha yenidir.
                return query
                    .Where(m => m.Status == MatchStatus.Completed)
                    .OrderByDescending(m => m.Id);
            }

            // Oynanan maçlar üstte, tarihi belli olmayanlar en altta
            return query
                .Where(m => m.Status == MatchStatus.Scheduled
                    || m.Status == MatchStatus.InProgress)
                .OrderByDescending(m => m.Status)
                .ThenBy(m => m.ScheduledAt == null)
                .ThenBy(m => m.ScheduledAt)
                .ThenBy(m => m.Id);
        }
    }
}
