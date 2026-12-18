using GoalBean.BLL.DTOs.Authentication;
using System.Security.Claims;

namespace GoalBean.BLL.Interfaces.Authentication
{
    public interface IAuthenticationService
    {
        Task<AuthUserDto?> LoginAsync(LoginDto dto);

        Task<AuthUserDto?> GetCurrentUserAsync(
            ClaimsPrincipal principal);

        Task LogoutAsync();
    }
}