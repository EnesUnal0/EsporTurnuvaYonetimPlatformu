using System.ComponentModel.DataAnnotations;
using Espor_Turnuva_Yönetim_Platformu.Models.Enums;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class Tournament
    {
        public int Id { get; set; }

        public int GameId { get; set; }

        public string CreatedByUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public TournamentParticipationType ParticipationType { get; set; }

        public TournamentFormat Format { get; set; }

        public int? MinTeamSize { get; set; }

        public int? MaxTeamSize { get; set; }

        public int MaxEntries { get; set; } = 16;

        public DateTime StartAt { get; set; }

        public TournamentStatus Status { get; set; } = TournamentStatus.Draft;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Game Game { get; set; } = null!;

        public ApplicationUser CreatedByUser { get; set; } = null!;

        public ICollection<TournamentEntry> Entries { get; set; } = new List<TournamentEntry>();

        public ICollection<Match> Matches { get; set; } = new List<Match>();

        public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    }
}