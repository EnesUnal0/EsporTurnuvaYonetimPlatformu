using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class Announcement
    {
        public int Id { get; set; }

        public int? TournamentId { get; set; }

        public string AuthorUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsPublished { get; set; } = false;

        public Tournament? Tournament { get; set; }

        public ApplicationUser AuthorUser { get; set; } = null!;
    }
}