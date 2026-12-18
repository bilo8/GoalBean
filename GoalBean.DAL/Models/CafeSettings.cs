namespace GoalBean.DAL.Models;

public class CafeSettings
{
    public int CafeSettingsId { get; set; }

    public string CafeName { get; set; } = "Goal & Bean";

    public string Address { get; set; } = "Abu Samra, Tripoli";

    public decimal ExchangeRate { get; set; } = 90000m;
}