using Microsoft.AspNetCore.Identity;
using PersonelTakipApp.Models;

namespace PersonelTakipApp.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Yonetici", "Personel" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var yoneticiEmail = "yonetici@personeltakip.com";
            var existingAdmin = await userManager.FindByEmailAsync(yoneticiEmail);

            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = yoneticiEmail,
                    Email = yoneticiEmail,
                    EmailConfirmed = true,
                    AccountStatus = AccountStatus.Active,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, "Yonetici123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Yonetici");
                }
            }
        }
    }
}
