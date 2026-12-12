using Espor_Turnuva_Yönetim_Platformu.Models.Enums;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class TeamMember
    {
        public int Id { get; set; }

        public int TeamId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public TeamMemberRole Role { get; set; } = TeamMemberRole.Member;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public Team Team { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;
    }
}