using GoalBean.BLL.DTOs.Authentication;
using GoalBean.BLL.Interfaces.Authentication;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(
            IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [AllowAnonymous]
        [HttpGet("csrf")]
        public IActionResult GetCsrfToken(
            [FromServices] IAntiforgery antiforgery)
        {
            var tokens = antiforgery.GetAndStoreTokens(HttpContext);

            return Ok(new { token = tokens.RequestToken });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var user = await _authenticationService.LoginAsync(dto);

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid username or password."
                });
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            await _authenticationService.LogoutAsync();

            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var user = await _authenticationService
                .GetCurrentUserAsync(User);

            if (user == null)
                return Unauthorized();

            return Ok(user);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-check")]
        public IActionResult AdminCheck()
        {
            return Ok(new
            {
                message = "Admin access granted."
            });
        }
    }
}