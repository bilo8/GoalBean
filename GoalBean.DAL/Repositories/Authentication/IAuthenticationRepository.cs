using GoalBean.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace GoalBean.DAL.Repositories.Authentication
{
    public interface IAuthenticationRepository
    {
        Task<AppUser?> FindByUsernameAsync(string username);

        Task<AppUser?> GetUserAsync(ClaimsPrincipal principal);

        Task<SignInResult> SignInAsync(
            AppUser user,
            string password,
            bool rememberMe);

        Task<IList<string>> GetRolesAsync(AppUser user);

        Task SignOutAsync();
    }
}