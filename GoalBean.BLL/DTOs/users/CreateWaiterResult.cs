namespace GoalBean.BLL.DTOs.Users
{
    public record CreateWaiterResult(
        WaiterDto? Waiter,
        string[] Errors,
        bool IsConflict = false);
}