using GoalBean.BLL.Interfaces.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalBean.API.Controllers
{
    [ApiController]
    [Route("api/receipts")]
    [Authorize(Roles = "Admin")]
    public class ReceiptsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public ReceiptsController(IPaymentService service)
        {
            _service = service;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var receipt = await _service
                .GetReceiptAsync(id);

            if (receipt == null)
                return NotFound();

            return Ok(receipt);
        }

        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrder(
            int orderId)
        {
            var receipt = await _service
                .GetReceiptByOrderAsync(orderId);

            if (receipt == null)
                return NotFound();

            return Ok(receipt);
        }
    }
}