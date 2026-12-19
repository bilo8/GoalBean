using System.ComponentModel.DataAnnotations;

namespace GoalBean.BLL.DTOs.Users
{
    public class CreateWaiterDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}