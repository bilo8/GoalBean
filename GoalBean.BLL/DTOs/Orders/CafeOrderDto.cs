namespace GoalBean.BLL.DTOs.Orders
{
    public class CafeOrderDto
    {
        public int CafeOrderId { get; set; }

        public int? CafeTableId { get; set; }

        public int? TableNumber { get; set; }

        public string Status { get; set; }
            = string.Empty;

        public DateTime CreatedAt { get; set; }

        public decimal ExchangeRate { get; set; }

        public decimal TotalUSD { get; set; }

        public long TotalLBP { get; set; }

        public List<OrderItemDto> OrderItems { get; set; }
            = new();
    }
}