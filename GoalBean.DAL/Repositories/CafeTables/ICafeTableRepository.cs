using GoalBean.DAL.Models;

namespace GoalBean.DAL.Repositories.CafeTables
{
    public interface ICafeTableRepository
    {
        Task<List<CafeTable>> GetAllAsync(bool activeOnly);

        Task<CafeTable?> GetByIdAsync(int id);

        Task<bool> NumberExistsAsync(
            int number, int? excludeId = null);

        Task<bool> HasOpenOrderAsync(int id);

        Task AddAsync(CafeTable table);

        Task<bool> SaveChangesAsync();
    }
}