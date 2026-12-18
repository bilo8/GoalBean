using GoalBean.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace GoalBean.API.Infrastructure
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var roleManager = services
                .GetRequiredService<RoleManager<IdentityRole<int>>>();

            var userManager = services
                .GetRequiredService<UserManager<AppUser>>();

            string[] roles = { "Admin", "Waiter" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole<int>(role));

                    EnsureSuccess(result);
                }
            }

            var email = configuration["SeedAdmin:Email"];
            var password = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email))
                throw new InvalidOperationException(
                    "SeedAdmin:Email is missing.");

            var admin = await userManager.FindByEmailAsync(email);

            if (admin != null)
            {
                if (!await userManager.IsInRoleAsync(admin, "Admin"))
                    throw new InvalidOperationException(
                        "This email belongs to a non-admin account.");

                return;
            }

            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException(
                    "SeedAdmin:Password is missing.");

            admin = new AppUser
            {
                FullName = "Goal Bean Admin",
                UserName = email,
                Email = email,
                IsActive = true
            };

            EnsureSuccess(await userManager.CreateAsync(
                admin, password));

            EnsureSuccess(await userManager.AddToRoleAsync(
                admin, "Admin"));
        }

        private static void EnsureSuccess(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(e => e.Description)));
            }
        }
    }
}