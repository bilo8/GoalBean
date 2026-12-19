using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Products
{
    public class ProductUpsertDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal PriceUSD { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}