using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Orders
{
    public class AddOrderItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}