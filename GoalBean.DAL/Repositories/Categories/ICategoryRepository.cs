using GoalBean.DAL.Models;

namespace GoalBean.DAL.Repositories.Categories
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<bool> HasProductsAsync(int id);

        Task AddAsync(Category category);
        void Remove(Category category);
        Task SaveChangesAsync();
    }
}