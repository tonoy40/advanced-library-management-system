using ALMS.Web.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace ALMS.Web.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                AppRoles.Member,
                AppRoles.Librarian,
                AppRoles.Administrator
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            $"Failed to create role: {role}");
                    }
                }
            }
        }
    }
}