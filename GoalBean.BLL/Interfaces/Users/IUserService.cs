using GoalBean.BLL.DTOs.Users;

namespace GoalBean.BLL.Interfaces.Users
{
    public interface IUserService
    {
        Task<CreateWaiterResult> CreateWaiterAsync(
            CreateWaiterDto dto);
    }
}