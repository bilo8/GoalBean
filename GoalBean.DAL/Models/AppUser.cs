using Microsoft.AspNetCore.Identity;

namespace GoalBean.DAL.Models;

public class AppUser : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}