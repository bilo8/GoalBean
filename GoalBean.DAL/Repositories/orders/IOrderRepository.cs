using GoalBean.DAL.Models;
using CafeSettingsEntity = GoalBean.DAL.Models.CafeSettings;

namespace GoalBean.DAL.Repositories.Orders
{
    public interface IOrderRepository
    {
        Task<List<CafeOrder>> GetOpenOrdersAsync();
        Task<CafeOrder?> GetByIdAsync(int id);
        Task<CafeOrder?> GetForUpdateAsync(int id);

        Task<bool> HasOpenOrderAsync(int cafeTableId);
        Task<CafeTable?> GetTableAsync(int id);
        Task<Product?> GetProductAsync(int id);
        Task<CafeSettingsEntity?> GetSettingsAsync();

        Task AddOrderAsync(CafeOrder order);
        void RemoveItem(OrderItem item);
        Task SaveChangesAsync();

        Task<T> InTransactionAsync<T>(Func<Task<T>> action);
    }
}