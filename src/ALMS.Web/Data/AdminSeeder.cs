using ALMS.Web.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace ALMS.Web.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAdminAsync(
            IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var config = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            string? email = config["AdminSeed:Email"];
            string? password = config["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
    string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    FullName = "System Administrator",
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    IsActive = true
                };

                var result = await userManager.CreateAsync(
                    admin, password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ",
                            result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(
                    admin, AppRoles.Administrator))
            {
                var result = await userManager.AddToRoleAsync(
                    admin, AppRoles.Administrator);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Could not assign Administrator role.");
                }
            }
        }
    }
}