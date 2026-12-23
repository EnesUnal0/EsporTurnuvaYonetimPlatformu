namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class HomeViewModel
    {
        // Sayfanın en üstündeki maç
        public MatchCardViewModel? FeaturedMatch { get; set; }

        public List<TournamentCardViewModel> Tournaments { get; set; } = new();
    }
}
