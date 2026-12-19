using GoalBean.BLL.DTOs.CafeSettings;

namespace GoalBean.BLL.Interfaces.CafeSettings
{
    public interface ICafeSettingsService
    {
        Task<CafeSettingsDto?> GetAsync();

        Task<CafeSettingsDto?> UpdateAsync(
            UpdateCafeSettingsDto dto);
    }
}