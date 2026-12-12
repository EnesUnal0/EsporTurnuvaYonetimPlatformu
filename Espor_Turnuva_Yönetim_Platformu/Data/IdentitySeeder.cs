using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Espor_Turnuva_Yönetim_Platformu.Models;

namespace Espor_Turnuva_Yönetim_Platformu.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var roleManager = services
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = services
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Rolleri oluştur
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join(", ",
                                result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Admin bilgilerini gizli ayarlardan al
            var adminEmail = configuration["Admin:Email"];
            var adminPassword = configuration["Admin:Password"];

            // Admin bilgileri girilmemişse rolleri oluşturmak yeterli.
            if (string.IsNullOrWhiteSpace(adminEmail) &&
                string.IsNullOrWhiteSpace(adminPassword))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin e-posta ve şifre ayarları birlikte girilmelidir.");
            }

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Platform Admin",
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(
                    admin, adminPassword);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Admin oluşturulamadı: " +
                        string.Join(", ",
                            createResult.Errors.Select(e => e.Description)));
                }
            }

            // Kullanıcı Admin rolünde değilse ekle
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    admin, "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Admin rolü atanamadı.");
                }
            }
        }
    }
}