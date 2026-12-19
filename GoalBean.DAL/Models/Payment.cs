using GoalBean.DAL.Enums;

namespace GoalBean.DAL.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int CafeOrderId { get; set; }

    public CafeOrder CafeOrder { get; set; } = null!;

    public PaymentMethod Method { get; set; }

    public Currency Currency { get; set; }

    public decimal Amount { get; set; }
    public decimal AmountReceived { get; set; }

    public string? ReferenceNumber { get; set; }

    public int ReceivedByUserId { get; set; }

    public AppUser ReceivedByUser { get; set; } = null!;

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
}