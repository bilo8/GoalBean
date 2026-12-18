namespace GoalBean.DAL.Models;

public class Expense
{
    public int ExpenseId { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal AmountUSD { get; set; }

    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
}