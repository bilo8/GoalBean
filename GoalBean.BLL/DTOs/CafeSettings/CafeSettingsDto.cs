namespace GoalBean.BLL.DTOs.CafeSettings
{
    public class CafeSettingsDto
    {
        public int CafeSettingsId { get; set; }
        public string CafeName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
    }
}