using GoalBean.BLL.DTOs.Users;
using GoalBean.BLL.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("waiters")]
        public async Task<IActionResult> CreateWaiter(
            [FromBody] CreateWaiterDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _userService.CreateWaiterAsync(dto);

            if (result.IsConflict)
                return Conflict(new { errors = result.Errors });

            if (result.Waiter == null)
                return BadRequest(new { errors = result.Errors });

            return StatusCode(StatusCodes.Status201Created,
                result.Waiter);
        }
    }
}