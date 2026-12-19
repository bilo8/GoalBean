using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Categories
{
    public class CategoryUpsertDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}