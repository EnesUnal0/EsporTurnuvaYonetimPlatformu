namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepository<Game> _games;
        private readonly IRepository<Team> _teams;
        private readonly IRepository<Tournament> _tournaments;
        private readonly IRepository<ApplicationUser> _users;
        private readonly ITournamentEntryService _entries;
        private readonly IMatchService _matches;

        public DashboardService(
            IRepository<Game> games,
            IRepository<Team> teams,
            IRepository<Tournament> tournaments,
            IRepository<ApplicationUser> users,
            ITournamentEntryService entries,
            IMatchService matches)
        {
            _games = games;
            _teams = teams;
            _tournaments = tournaments;
            _users = users;
            _entries = entries;
            _matches = matches;
        }

        public async Task<DashboardViewModel> GetAsync()
        {
            return new DashboardViewModel
            {
                GameCount = await _games.Query().CountAsync(g => g.IsActive),
                TeamCount = await _teams.Query().CountAsync(),
                ActiveTournamentCount = await _tournaments.Query().CountAsync(
                    t => t.Status == TournamentStatus.Open
                        || t.Status == TournamentStatus.InProgress),
                UserCount = await _users.Query().CountAsync(),
                PendingEntries = await _entries.GetPendingAsync(5),
                OpenMatches = await _matches.GetLatestAsync(results: false, count: 5)
            };
        }
    }
}
