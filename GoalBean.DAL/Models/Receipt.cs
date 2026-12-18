namespace GoalBean.DAL.Models;

public class Receipt
{
    public int ReceiptId { get; set; }

    public int CafeOrderId { get; set; }

    public CafeOrder CafeOrder { get; set; } = null!;

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
}