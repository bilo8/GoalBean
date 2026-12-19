using GoalBean.BLL.DTOs.CafeSettings;
using GoalBean.BLL.Interfaces.CafeSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/cafe-settings")]
    [Authorize(Roles = "Admin")]
    public class CafeSettingsController : ControllerBase
    {
        private readonly ICafeSettingsService _service;

        public CafeSettingsController(
            ICafeSettingsService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var settings = await _service.GetAsync();

            if (settings == null)
                return NotFound();

            return Ok(settings);
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateCafeSettingsDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")]
            string? csrfToken)
        {
            var settings = await _service.UpdateAsync(dto);

            if (settings == null)
                return NotFound(new
                {
                    message = "Initialize café settings first."
                });

            return Ok(settings);
        }
    }
}