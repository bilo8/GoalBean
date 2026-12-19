using GoalBean.BLL.DTOs.Orders;

namespace GoalBean.BLL.Interfaces.Orders
{
    public interface IOrderService
    {
        Task<List<CafeOrderDto>> GetOpenOrdersAsync();
        Task<CafeOrderDto?> GetByIdAsync(int id);

        Task<OrderResult> OpenAsync(int userId, OpenOrderDto dto);

        Task<OrderResult> AddItemAsync(
            int orderId, AddOrderItemDto dto);

        Task<OrderResult> UpdateItemAsync(
            int orderId, int itemId, UpdateOrderItemDto dto);

        Task<OrderResult> RemoveItemAsync(
            int orderId, int itemId);
    }
}