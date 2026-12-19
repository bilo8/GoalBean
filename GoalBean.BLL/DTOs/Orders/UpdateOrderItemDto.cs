using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Orders
{
    public class UpdateOrderItemDto
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}