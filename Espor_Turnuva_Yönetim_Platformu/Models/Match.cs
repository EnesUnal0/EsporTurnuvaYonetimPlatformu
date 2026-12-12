using Espor_Turnuva_Yönetim_Platformu.Models.Enums;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class Match
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }

        public int ParticipantAEntryId { get; set; }

        public int ParticipantBEntryId { get; set; }

        public int? WinnerEntryId { get; set; }

        public int TeamAScore { get; set; } = 0;

        public int TeamBScore { get; set; } = 0;

        public DateTime? ScheduledAt { get; set; }

        public MatchStatus Status { get; set; } = MatchStatus.Scheduled;

        public Tournament Tournament { get; set; } = null!;

        public TournamentEntry ParticipantAEntry { get; set; } = null!;

        public TournamentEntry ParticipantBEntry { get; set; } = null!;

        public TournamentEntry? WinnerEntry { get; set; }
    }
}