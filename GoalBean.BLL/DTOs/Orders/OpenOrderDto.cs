using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Orders
{
    public class OpenOrderDto
    {
        [Range(1, int.MaxValue)]
        public int CafeTableId { get; set; }
    }
}