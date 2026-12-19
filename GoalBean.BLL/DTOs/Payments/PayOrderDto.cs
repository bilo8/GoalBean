using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Payments
{
    public class PayOrderDto
    {
        [Required]
        public string Method { get; set; } = string.Empty;

        [Required]
        public string Currency { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal Amount { get; set; }

        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }
    }
}