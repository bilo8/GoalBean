using GoalBean.BLL.DTOs.CafeTables;

namespace GoalBean.BLL.Interfaces.CafeTables
{
    public interface ICafeTableService
    {
        Task<List<CafeTableDto>> GetAllAsync(bool activeOnly);

        Task<CafeTableDto?> GetByIdAsync(int id);

        Task<CafeTableResult> CreateAsync(CafeTableUpsertDto dto);

        Task<CafeTableResult> UpdateAsync(
            int id, CafeTableUpsertDto dto);
    }
}