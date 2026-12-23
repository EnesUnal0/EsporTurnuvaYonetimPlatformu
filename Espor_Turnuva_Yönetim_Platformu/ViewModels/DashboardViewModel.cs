namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class DashboardViewModel
    {
        public int GameCount { get; set; }

        public int TeamCount { get; set; }

        public int ActiveTournamentCount { get; set; }

        public int UserCount { get; set; }

        public List<EntryViewModel> PendingEntries { get; set; } = new();

        public List<MatchCardViewModel> OpenMatches { get; set; } = new();
    }
}
