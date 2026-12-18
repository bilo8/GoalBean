using GoalBean.DAL.Enums;

namespace GoalBean.DAL.Models;

public class CafeOrder
{
    public int CafeOrderId { get; set; }

    public int? CafeTableId { get; set; }

    public CafeTable? CafeTable { get; set; }

    public int CreatedByUserId { get; set; }

    public AppUser CreatedByUser { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public OrderStatus Status { get; set; } = OrderStatus.Open;

    public decimal ExchangeRate { get; set; } = 90000m;

    public decimal TotalUSD { get; set; }

    public long TotalLBP { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();

    public ICollection<Payment> Payments { get; set; }
        = new List<Payment>();

    public Receipt? Receipt { get; set; }
}