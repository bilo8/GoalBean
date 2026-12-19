using System.Security.Claims;
using GoalBean.BLL.DTOs.Orders;
using GoalBean.BLL.Interfaces.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize(Roles = "Admin,Waiter")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        [HttpGet("open")]
        public async Task<IActionResult> GetOpen()
        {
            var orders = await _service.GetOpenOrdersAsync();

            if (orders.Count == 0)
                return NoContent();

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _service.GetByIdAsync(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost("open")]
        public async Task<IActionResult> Open(
            [FromBody] OpenOrderDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int id))
                return Unauthorized();

            var result = await _service.OpenAsync(id, dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data!.CafeOrderId },
                result.Data);
        }

        [HttpPost("{id:int}/items")]
        public async Task<IActionResult> AddItem(
            int id,
            [FromBody] AddOrderItemDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.AddItemAsync(id, dto);

            return Respond(result);
        }

        [HttpPut("{id:int}/items/{itemId:int}")]
        public async Task<IActionResult> UpdateItem(
            int id,
            int itemId,
            [FromBody] UpdateOrderItemDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.UpdateItemAsync(
                id, itemId, dto);

            return Respond(result);
        }

        [HttpDelete("{id:int}/items/{itemId:int}")]
        public async Task<IActionResult> RemoveItem(
            int id,
            int itemId,
            [FromHeader(Name = "X-CSRF-TOKEN")] string? csrfToken)
        {
            var result = await _service.RemoveItemAsync(
                id, itemId);

            return Respond(result);
        }

        private IActionResult Respond(OrderResult result)
        {
            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return Ok(result.Data);
        }

        private IActionResult HandleError(OrderError error)
        {
            return error switch
            {
                OrderError.NotFound or
                OrderError.TableNotFound or
                OrderError.ProductNotFound or
                OrderError.ItemNotFound =>
                    NotFound(new { error = error.ToString() }),

                OrderError.TableOccupied or
                OrderError.TableInactive or
                OrderError.OrderClosed or
                OrderError.ProductUnavailable or
                OrderError.WriteConflict =>
                    Conflict(new { error = error.ToString() }),

                OrderError.SettingsMissing =>
                    StatusCode(503, new
                    {
                        message = "Configure the café exchange rate first."
                    }),

                _ => BadRequest(new { error = error.ToString() })
            };
        }
    }
}