using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace Espor_Turnuva_Yönetim_Platformu.ViewModels
{
    public class MatchCardViewModel
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }

        public string TournamentName { get; set; } = string.Empty;

        public int TeamCount { get; set; }

        public int Round { get; set; }

        public string TeamAName { get; set; } = string.Empty;

        public string? TeamALogo { get; set; }

        public string TeamBName { get; set; } = string.Empty;

        public string? TeamBLogo { get; set; }

        public int ScoreA { get; set; }

        public int ScoreB { get; set; }

        public bool TeamAWon { get; set; }

        public bool TeamBWon { get; set; }

        public DateTime? ScheduledAt { get; set; }

        public MatchStatus Status { get; set; }

        public string RoundName => BracketHelper.RoundName(Round, TeamCount);

        // Oynanmamış maçta 0-0 yerine tire göster
        public bool HasScore =>
            Status == MatchStatus.InProgress || Status == MatchStatus.Completed;

        // Match entity'sini bu modele çeviren ortak ifade.
        // Expression olduğu için EF Core bunu SQL SELECT'e dönüştürür.
        public static readonly Expression<Func<Match, MatchCardViewModel>> FromMatch =
            m => new MatchCardViewModel
            {
                Id = m.Id,
                TournamentId = m.TournamentId,
                TournamentName = m.Tournament.Name,
                TeamCount = m.Tournament.Entries.Count(
                    e => e.Status == TournamentEntryStatus.Approved),
                Round = m.Round,
                TeamAName = m.ParticipantAEntry.Team!.Name,
                TeamALogo = m.ParticipantAEntry.Team!.LogoUrl,
                TeamBName = m.ParticipantBEntry.Team!.Name,
                TeamBLogo = m.ParticipantBEntry.Team!.LogoUrl,
                ScoreA = m.TeamAScore,
                ScoreB = m.TeamBScore,
                TeamAWon = m.WinnerEntryId == m.ParticipantAEntryId,
                TeamBWon = m.WinnerEntryId == m.ParticipantBEntryId,
                ScheduledAt = m.ScheduledAt,
                Status = m.Status
            };
    }

    public class MatchListViewModel
    {
        // true: sonuçlar, false: fikstür
        public bool Results { get; set; }

        public PagedResult<MatchCardViewModel> Result { get; set; } = new();
    }

    public class MatchFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        // Yalnızca ekranda göstermek için
        public MatchCardViewModel? Match { get; set; }

        [Display(Name = "Maç tarihi")]
        public DateTime? ScheduledAt { get; set; }

        [Required(ErrorMessage = "Durum seçmelisiniz.")]
        [Display(Name = "Durum")]
        public MatchStatus? Status { get; set; }

        [Required(ErrorMessage = "Skoru girin.")]
        [Range(0, 999, ErrorMessage = "Skor 0-999 arasında olmalıdır.")]
        [Display(Name = "Skor")]
        public int? ScoreA { get; set; } = 0;

        [Required(ErrorMessage = "Skoru girin.")]
        [Range(0, 999, ErrorMessage = "Skor 0-999 arasında olmalıdır.")]
        [Display(Name = "Skor")]
        public int? ScoreB { get; set; } = 0;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Status == MatchStatus.Completed && ScoreA == ScoreB)
            {
                yield return new ValidationResult(
                    "Tek eleme maçı berabere bitemez. Skorlar farklı olmalıdır.",
                    new[] { nameof(ScoreB) });
            }

            // Oynanmamış maçın skoru olamaz. Skoru sessizce silmek yerine uyar.
            if (Status == MatchStatus.Scheduled && (ScoreA > 0 || ScoreB > 0))
            {
                yield return new ValidationResult(
                    "Skor girdiniz ama durum \"Planlandı\". Maç bittiyse \"Tamamlandı\" seçin, oynanmadıysa skorları 0 yapın.",
                    new[] { nameof(Status) });
            }
        }
    }
}
