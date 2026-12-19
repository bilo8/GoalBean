using GoalBean.BLL.DTOs.Categories;
using GoalBean.BLL.Interfaces.Categories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Waiter")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _service.GetAllAsync();

            if (categories.Count == 0)
                return NoContent();

            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _service.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CategoryUpsertDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.CreateAsync(dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data!.CategoryId },
                result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] CategoryUpsertDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return Ok(result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.DeleteAsync(id);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return NoContent();
        }

        private IActionResult HandleError(CategoryError error)
        {
            return error switch
            {
                CategoryError.NotFound =>
                    NotFound(new { message = "Category not found." }),

                CategoryError.DuplicateName =>
                    Conflict(new { message = "Category already exists." }),

                CategoryError.HasProducts =>
                    Conflict(new
                    {
                        message = "Move or remove the products first."
                    }),

                CategoryError.InvalidName =>
                    BadRequest(new { message = "Invalid category name." }),

                _ => StatusCode(500)
            };
        }
    }
}