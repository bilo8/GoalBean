using GoalBean.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace GoalBean.DAL.Repositories.Authentication
{
    public class AuthenticationRepository
        : IAuthenticationRepository
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthenticationRepository(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<AppUser?> FindByUsernameAsync(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        public async Task<AppUser?> GetUserAsync(
            ClaimsPrincipal principal)
        {
            return await _userManager.GetUserAsync(principal);
        }

        public async Task<SignInResult> SignInAsync(
            AppUser user,
            string password,
            bool rememberMe)
        {
            if (!user.IsActive)
                return SignInResult.NotAllowed;

            return await _signInManager.PasswordSignInAsync(
                user,
                password,
                isPersistent: rememberMe,
                lockoutOnFailure: true);
        }

        public async Task<IList<string>> GetRolesAsync(AppUser user)
        {
            return await _userManager.GetRolesAsync(user);
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}