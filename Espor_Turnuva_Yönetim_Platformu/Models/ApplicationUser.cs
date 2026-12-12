using Microsoft.AspNetCore.Identity;

namespace Espor_Turnuva_Yönetim_Platformu.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}