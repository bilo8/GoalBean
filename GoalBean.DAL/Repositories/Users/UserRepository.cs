using GoalBean.DAL.Data;
using GoalBean.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.DAL.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly AppDbContext _context;

        public UserRepository(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<(AppUser? User, IdentityResult Result)>
            CreateWaiterAsync(AppUser user, string password)
        {
            const string role = "Waiter";

            if (!await _roleManager.RoleExistsAsync(role))
                throw new InvalidOperationException(
                    "Waiter role has not been seeded.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var createResult = await _userManager
                .CreateAsync(user, password);

            if (!createResult.Succeeded)
                return (null, createResult);

            var roleResult = await _userManager
                .AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
                return (null, roleResult);

            await transaction.CommitAsync();

            return (user, IdentityResult.Success);
        }
    }
}