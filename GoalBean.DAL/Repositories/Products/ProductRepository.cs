using GoalBean.DAL.Data;
using GoalBean.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.DAL.Repositories.Products
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync(
            bool availableOnly)
        {
            var query = _context.Products.AsNoTracking();

            if (availableOnly)
                query = query.Where(p => p.IsAvailable);

            return await query
                .OrderBy(p => p.CategoryId)
                .ThenBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .AsTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<bool> CategoryExistsAsync(
            int categoryId)
        {
            return await _context.Categories
                .AnyAsync(c => c.CategoryId == categoryId);
        }

        public async Task<bool> NameExistsAsync(
            string name,
            int categoryId,
            int? excludeId = null)
        {
            string normalizedName = name.Trim().ToUpperInvariant();

            return await _context.Products.AnyAsync(p =>
                p.CategoryId == categoryId &&
                p.Name.ToUpper() == normalizedName &&
                (!excludeId.HasValue ||
                 p.ProductId != excludeId.Value));
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}