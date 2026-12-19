using GoalBean.DAL.Models;

namespace GoalBean.DAL.Repositories.Products
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync(bool availableOnly);

        Task<Product?> GetByIdAsync(int id);

        Task<bool> CategoryExistsAsync(int categoryId);

        Task<bool> NameExistsAsync(
            string name,
            int categoryId,
            int? excludeId = null);

        Task AddAsync(Product product);

        Task SaveChangesAsync();
    }
}