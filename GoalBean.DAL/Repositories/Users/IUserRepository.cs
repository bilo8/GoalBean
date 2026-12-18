using GoalBean.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace GoalBean.DAL.Repositories.Users
{
    public interface IUserRepository
    {
        Task<(AppUser? User, IdentityResult Result)>
            CreateWaiterAsync(AppUser user, string password);
    }
}