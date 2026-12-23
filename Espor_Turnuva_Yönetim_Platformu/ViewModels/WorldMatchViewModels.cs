namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    // PandaScore'dan gelen profesyonel maç
    public class WorldMatchViewModel
    {
        public string LeagueName { get; set; } = string.Empty;

        public string StageName { get; set; } = string.Empty;

        public string TeamAName { get; set; } = "Belli değil";

        public string? TeamALogo { get; set; }

        public string TeamBName { get; set; } = "Belli değil";

        public string? TeamBLogo { get; set; }

        // Maç başlamadıysa null
        public int? ScoreA { get; set; }

        public int? ScoreB { get; set; }

        public DateTime? BeginAt { get; set; }

        public string? StreamUrl { get; set; }
    }

    public class WorldMatchListViewModel
    {
        // Seçili oyun ve sekme
        public string Game { get; set; } = string.Empty;

        public string Tab { get; set; } = string.Empty;

        // Adreste kullanılan kısa ad -> ekranda görünen ad
        public IReadOnlyDictionary<string, string> Games { get; set; } =
            new Dictionary<string, string>();

        public IReadOnlyDictionary<string, string> Tabs { get; set; } =
            new Dictionary<string, string>();

        public PagedResult<WorldMatchViewModel> Result { get; set; } = new();

        // Maçlar alınamadıysa kullanıcıya gösterilecek açıklama
        public string? ErrorMessage { get; set; }
    }
}
