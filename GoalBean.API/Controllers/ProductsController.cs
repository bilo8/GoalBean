using GoalBean.BLL.DTOs.Products;
using GoalBean.BLL.Interfaces.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Waiter")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] bool includeUnavailable = false)
        {
            bool availableOnly =
                !User.IsInRole("Admin") || !includeUnavailable;

            var products = await _service
                .GetAllAsync(availableOnly);

            if (products.Count == 0)
                return NoContent();

            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            if (!product.IsAvailable && !User.IsInRole("Admin"))
                return NotFound();

            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] ProductUpsertDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.CreateAsync(dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data!.ProductId },
                result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductUpsertDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return Ok(result.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/availability")]
        public async Task<IActionResult> SetAvailability(
            int id,
            [FromBody] ProductAvailabilityDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.SetAvailabilityAsync(
                id, dto.IsAvailable);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return Ok(result.Data);
        }

        private IActionResult HandleError(ProductError error)
        {
            return error switch
            {
                ProductError.NotFound =>
                    NotFound(new { message = "Product not found." }),

                ProductError.CategoryNotFound =>
                    BadRequest(new { message = "Category not found." }),

                ProductError.DuplicateName =>
                    Conflict(new
                    {
                        message = "Product already exists in this category."
                    }),

                ProductError.InvalidName =>
                    BadRequest(new { message = "Invalid product name." }),

                ProductError.InvalidPrice =>
                    BadRequest(new
                    {
                        message = "Price must be positive with at most two decimal places."
                    }),

                _ => StatusCode(500)
            };
        }
    }
}