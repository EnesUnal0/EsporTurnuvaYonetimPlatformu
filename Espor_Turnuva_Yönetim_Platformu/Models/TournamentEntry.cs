using Espor_Turnuva_Yönetim_Platformu.Models.Enums;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class TournamentEntry
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }

        public int? TeamId { get; set; }

        public string? UserId { get; set; }

        public TournamentEntryStatus Status { get; set; } =
            TournamentEntryStatus.Pending;

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

        public string? ReviewedByUserId { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public Tournament Tournament { get; set; } = null!;

        public Team? Team { get; set; }

        public ApplicationUser? User { get; set; }

        public ApplicationUser? ReviewedByUser { get; set; }
    }
}