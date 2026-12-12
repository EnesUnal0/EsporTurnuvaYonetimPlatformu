using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class Team
    {
        public int Id { get; set; }

        public int GameId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(10)]
        public string? Tag { get; set; }

        public string? LogoUrl { get; set; }

        [Required]
        public string CreatedByUserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Game Game { get; set; } = null!;

        public ApplicationUser CreatedByUser { get; set; } = null!;

        public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();

        public ICollection<TournamentEntry> TournamentEntries { get; set; } = new List<TournamentEntry>();
    }
}