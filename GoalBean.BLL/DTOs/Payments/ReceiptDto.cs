using GoalBean.BLL.DTOs.Orders;

namespace GoalBean.BLL.DTOs.Payments
{
    public class ReceiptDto
    {
        public int ReceiptId { get; set; }
        public int CafeOrderId { get; set; }
        public int? TableNumber { get; set; }

        public DateTime IssuedAt { get; set; }

        public decimal ExchangeRate { get; set; }
        public decimal TotalUSD { get; set; }
        public long TotalLBP { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;

        public decimal Amount { get; set; }
        public decimal AmountReceived { get; set; }

        public decimal ChangeDue => AmountReceived - Amount;

        public string? ReferenceNumber { get; set; }

        public List<OrderItemDto> Items { get; set; } = new();
    }
}