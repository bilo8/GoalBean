namespace GoalBean.DAL.Models;

public class OrderItem
{
    public int OrderItemId { get; set; }

    public int CafeOrderId { get; set; }

    public CafeOrder CafeOrder { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPriceUSD { get; set; }

    public string ProductNameSnapshot { get; set; } = string.Empty;
}