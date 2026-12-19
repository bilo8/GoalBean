namespace GoalBean.BLL.DTOs.Products
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal PriceUSD { get; set; }
        public bool IsAvailable { get; set; }
        public int CategoryId { get; set; }
    }
}