using GoalBean.BLL.DTOs.Authentication;
using GoalBean.BLL.Interfaces.Authentication;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.Authentication;
using System.Security.Claims;

namespace GoalBean.BLL.Services.Authentication
{
    public class AuthenticationService
        : IAuthenticationService
    {
        private readonly IAuthenticationRepository
            _authenticationRepository;

        public AuthenticationService(
            IAuthenticationRepository authenticationRepository)
        {
            _authenticationRepository =
                authenticationRepository;
        }

        public async Task<AuthUserDto?> LoginAsync(
            LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return null;
            }

            var user = await _authenticationRepository
                .FindByUsernameAsync(dto.Username.Trim());

            if (user == null || !user.IsActive)
                return null;

            var result = await _authenticationRepository
                .SignInAsync(
                    user,
                    dto.Password,
                    dto.RememberMe);

            if (!result.Succeeded)
                return null;

            return await MapUserAsync(user);
        }

        public async Task<AuthUserDto?> GetCurrentUserAsync(
            ClaimsPrincipal principal)
        {
            if (principal.Identity?.IsAuthenticated != true)
                return null;

            var user = await _authenticationRepository
                .GetUserAsync(principal);

            if (user == null || !user.IsActive)
                return null;

            return await MapUserAsync(user);
        }

        public async Task LogoutAsync()
        {
            await _authenticationRepository.SignOutAsync();
        }

        private async Task<AuthUserDto> MapUserAsync(
            AppUser user)
        {
            var roles = await _authenticationRepository
                .GetRolesAsync(user);

            return new AuthUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.UserName ?? string.Empty,
                Roles = roles
            };
        }
    }
}