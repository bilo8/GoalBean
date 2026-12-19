using GoalBean.BLL.DTOs.Products;

namespace GoalBean.BLL.Interfaces.Products
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync(bool availableOnly);

        Task<ProductDto?> GetByIdAsync(int id);

        Task<ProductResult> CreateAsync(ProductUpsertDto dto);

        Task<ProductResult> UpdateAsync(
            int id, ProductUpsertDto dto);

        Task<ProductResult> SetAvailabilityAsync(
            int id, bool isAvailable);
    }
}