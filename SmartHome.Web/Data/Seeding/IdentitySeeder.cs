using Microsoft.AspNetCore.Identity;
using SmartHome.Web.Common;
using SmartHome.Web.Data.Entities;

namespace SmartHome.Web.Data.Seeding
{
    // Създава ролите и демо акаунтите при стартиране, само ако още ги няма
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (string role in new[] { RoleNames.Administrator, RoleNames.User })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserAsync(userManager, configuration.GetSection("SeedUsers:Admin"), RoleNames.Administrator);
            await EnsureUserAsync(userManager, configuration.GetSection("SeedUsers:User"), RoleNames.User);
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            IConfigurationSection section,
            string role)
        {
            string? email = section["Email"];
            string? password = section["Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    DisplayName = section["DisplayName"]
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    string errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Неуспешно създаване на потребител {email}: {errors}");
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}