using System.ComponentModel.DataAnnotations;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Team> Teams { get; set; } = new List<Team>();

        public ICollection<Tournament> Tournaments { get; set; } = new List<Tournament>();
    }
}