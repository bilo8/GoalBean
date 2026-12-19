using System.Security.Claims;
using GoalBean.BLL.DTOs.Payments;
using GoalBean.BLL.Interfaces.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize(Roles = "Admin")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        [HttpPost("{id:int}/pay")]
        public async Task<IActionResult> Pay(
            int id,
            [FromBody] PayOrderDto dto,
            [FromHeader(Name = "X-CSRF-TOKEN")]
            string? csrfToken)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out int adminId))
                return Unauthorized();

            var result = await _service.PayOrderAsync(
                id, adminId, dto);

            if (result.Error.HasValue)
                return HandleError(result.Error.Value);

            return Ok(result.Receipt);
        }

        private IActionResult HandleError(PaymentError error)
        {
            return error switch
            {
                PaymentError.OrderNotFound =>
                    NotFound(new { error = error.ToString() }),

                PaymentError.OrderClosed or
                PaymentError.WriteConflict =>
                    Conflict(new { error = error.ToString() }),

                _ => BadRequest(new { error = error.ToString() })
            };
        }
    }
}