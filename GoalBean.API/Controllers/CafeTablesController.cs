using GoalBean.BLL.DTOs.CafeTables;
using GoalBean.BLL.Interfaces.CafeTables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Waiter")]
    public class CafeTablesController : ControllerBase
    {
        private readonly ICafeTableService _service;

        public CafeTablesController(ICafeTableService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] bool includeInactive = false)
        {
            bool activeOnly =
                !User.IsInRole("Admin") || !includeInactive;

            var tables = await _service.GetAllAsync(activeOnly);

            if (tables.Count == 0)
                return NoContent();

            return Ok(tables);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var table = await _service.GetByIdAsync(id);

            if (table == null)
                return NotFound();

            if (!table.IsActive && !User.IsInRole("Admin"))
                return NotFound();

            return Ok(table);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CafeTableUpsertDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.CreateAsync(dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data!.CafeTableId },
                result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] CafeTableUpsertDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return Ok(result.Data);
        }

        private IActionResult HandleError(CafeTableError error)
        {
            return error switch
            {
                CafeTableError.NotFound =>
                    NotFound(new { message = "Table not found." }),

                CafeTableError.InvalidDetails =>
                    BadRequest(new { message = "Invalid table details." }),

                CafeTableError.DuplicateNumber =>
                    Conflict(new { message = "Table number already exists." }),

                CafeTableError.HasOpenOrder =>
                    Conflict(new
                    {
                        message = "Table has an open order."
                    }),

                _ => StatusCode(500)
            };
        }
    }
}