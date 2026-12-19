using GoalBean.DAL.Data;
using Microsoft.EntityFrameworkCore;
using CafeSettingsEntity = GoalBean.DAL.Models.CafeSettings;

namespace GoalBean.DAL.Repositories.Settings
{
    public class CafeSettingsRepository : ICafeSettingsRepository
    {
        private readonly AppDbContext _context;

        public CafeSettingsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CafeSettingsEntity?> GetAsync()
        {
            return await _context.CafeSettings
                .AsTracking()
                .OrderBy(s => s.CafeSettingsId)
                .FirstOrDefaultAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}