using GoalBean.BLL.DTOs.Categories;

namespace GoalBean.BLL.Interfaces.Categories
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);

        Task<CategoryResult> CreateAsync(CategoryUpsertDto dto);

        Task<CategoryResult> UpdateAsync(
            int id, CategoryUpsertDto dto);

        Task<CategoryResult> DeleteAsync(int id);
    }
}