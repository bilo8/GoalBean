using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.CafeSettings
{
    public class UpdateCafeSettingsDto : IValidatableObject
    {
        [Required]
        [MaxLength(100)]
        public string CafeName { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal ExchangeRate { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (decimal.Round(ExchangeRate, 2) != ExchangeRate)
            {
                yield return new ValidationResult(
                    "Exchange rate must have at most two decimal places.",
                    new[] { nameof(ExchangeRate) });
            }
        }
    }
}