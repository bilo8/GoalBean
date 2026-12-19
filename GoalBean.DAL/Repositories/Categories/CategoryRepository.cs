using GoalBean.DAL.Data;
using GoalBean.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.DAL.Repositories.Categories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .AsTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<bool> NameExistsAsync(
            string name, int? excludeId = null)
        {
            string normalizedName = name.Trim().ToUpperInvariant();

            return await _context.Categories.AnyAsync(c =>
                c.Name.ToUpper() == normalizedName &&
                (!excludeId.HasValue || c.CategoryId != excludeId.Value));
        }

        public async Task<bool> HasProductsAsync(int id)
        {
            return await _context.Products
                .AnyAsync(p => p.CategoryId == id);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public void Remove(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}