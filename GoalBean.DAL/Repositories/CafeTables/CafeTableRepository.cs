using GoalBean.DAL.Data;
using GoalBean.DAL.Enums;
using GoalBean.DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.DAL.Repositories.CafeTables
{
    public class CafeTableRepository : ICafeTableRepository
    {
        private readonly AppDbContext _context;

        public CafeTableRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CafeTable>> GetAllAsync(
            bool activeOnly)
        {
            var query = _context.CafeTables.AsNoTracking();

            if (activeOnly)
                query = query.Where(t => t.IsActive);

            return await query
                .OrderBy(t => t.TableNumber)
                .ToListAsync();
        }

        public async Task<CafeTable?> GetByIdAsync(int id)
        {
            return await _context.CafeTables
                .AsTracking()
                .FirstOrDefaultAsync(t => t.CafeTableId == id);
        }

        public async Task<bool> NumberExistsAsync(
            int number, int? excludeId = null)
        {
            return await _context.CafeTables.AnyAsync(t =>
                t.TableNumber == number &&
                (!excludeId.HasValue ||
                 t.CafeTableId != excludeId.Value));
        }

        public async Task<bool> HasOpenOrderAsync(int id)
        {
            return await _context.CafeOrders.AnyAsync(o =>
                o.CafeTableId == id &&
                o.Status == OrderStatus.Open);
        }

        public async Task AddAsync(CafeTable table)
        {
            await _context.CafeTables.AddAsync(table);
        }

        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sql &&
                      (sql.Number == 2601 || sql.Number == 2627))
            {
                return false;
            }
        }
    }
}