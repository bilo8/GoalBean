using GoalBean.BLL.DTOs.CafeSettings;
using GoalBean.BLL.Interfaces.CafeSettings;
using GoalBean.DAL.Repositories.Settings;
using CafeSettingsEntity = GoalBean.DAL.Models.CafeSettings;

namespace GoalBean.BLL.Services.CafeSettings
{
    public class CafeSettingsService : ICafeSettingsService
    {
        private readonly ICafeSettingsRepository _repository;

        public CafeSettingsService(
            ICafeSettingsRepository repository)
        {
            _repository = repository;
        }

        public async Task<CafeSettingsDto?> GetAsync()
        {
            var settings = await _repository.GetAsync();

            return settings == null ? null : Map(settings);
        }

        public async Task<CafeSettingsDto?> UpdateAsync(
            UpdateCafeSettingsDto dto)
        {
            var settings = await _repository.GetAsync();

            if (settings == null)
                return null;

            settings.CafeName = dto.CafeName.Trim();
            settings.Address = dto.Address.Trim();
            settings.ExchangeRate = dto.ExchangeRate;

            await _repository.SaveChangesAsync();

            return Map(settings);
        }

        private static CafeSettingsDto Map(
            CafeSettingsEntity settings)
        {
            return new CafeSettingsDto
            {
                CafeSettingsId = settings.CafeSettingsId,
                CafeName = settings.CafeName,
                Address = settings.Address,
                ExchangeRate = settings.ExchangeRate
            };
        }
    }
}