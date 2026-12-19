using CafeSettingsEntity = GoalBean.DAL.Models.CafeSettings;

namespace GoalBean.DAL.Repositories.Settings
{
    public interface ICafeSettingsRepository
    {
        Task<CafeSettingsEntity?> GetAsync();

        Task SaveChangesAsync();
    }
}