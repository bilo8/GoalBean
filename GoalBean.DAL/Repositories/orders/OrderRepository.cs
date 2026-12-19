using System.Data;
using GoalBean.DAL.Data;
using GoalBean.DAL.Enums;
using GoalBean.DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using CafeSettingsEntity = GoalBean.DAL.Models.CafeSettings;

namespace GoalBean.DAL.Repositories.Orders
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CafeOrder>> GetOpenOrdersAsync()
        {
            return await _context.CafeOrders
                .AsNoTracking()
                .Include(o => o.CafeTable)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .Where(o => o.Status == OrderStatus.Open)
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<CafeOrder?> GetByIdAsync(int id)
        {
            return await _context.CafeOrders
                .AsNoTracking()
                .Include(o => o.CafeTable)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.CafeOrderId == id);
        }

        public async Task<CafeOrder?> GetForUpdateAsync(int id)
        {
            return await _context.CafeOrders
                .AsTracking()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.CafeOrderId == id);
        }

        public async Task<bool> HasOpenOrderAsync(int cafeTableId)
        {
            return await _context.CafeOrders.AnyAsync(o =>
                o.CafeTableId == cafeTableId &&
                o.Status == OrderStatus.Open);
        }

        public async Task<CafeTable?> GetTableAsync(int id)
        {
            return await _context.CafeTables
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.CafeTableId == id);
        }

        public async Task<Product?> GetProductAsync(int id)
        {
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<CafeSettingsEntity?> GetSettingsAsync()
        {
            return await _context.CafeSettings
                .AsNoTracking()
                .OrderBy(s => s.CafeSettingsId)
                .FirstOrDefaultAsync();
        }

        public async Task AddOrderAsync(CafeOrder order)
        {
            await _context.CafeOrders.AddAsync(order);
        }

        public void RemoveItem(OrderItem item)
        {
            _context.OrderItems.Remove(item);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<T> InTransactionAsync<T>(
            Func<Task<T>> action)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var result = await action();

                await transaction.CommitAsync();

                return result;
            }
            catch (Exception ex) when (IsWriteConflict(ex))
            {
                throw new OrderWriteConflictException(ex);
            }
        }

        private static bool IsWriteConflict(Exception ex)
        {
            for (Exception? current = ex;
                 current != null;
                 current = current.InnerException)
            {
                if (current is DbUpdateConcurrencyException)
                    return true;

                if (current is SqlException sql &&
                    (sql.Number == 1205 ||
                     sql.Number == 2601 ||
                     sql.Number == 2627))
                {
                    return true;
                }
            }

            return false;
        }
    }
}