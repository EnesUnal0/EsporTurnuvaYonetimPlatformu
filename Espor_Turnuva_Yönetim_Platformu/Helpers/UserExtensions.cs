using System.Security.Claims;

namespace Espor_Turnuva_Yönetim_Platformu.Helpers
{
    public static class UserExtensions
    {
        // Giriş yapan kullanıcının Id'si. Giriş yapılmamışsa null döner.
        public static string? GetUserId(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
