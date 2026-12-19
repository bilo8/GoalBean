using GoalBean.BLL.DTOs.Products;
using GoalBean.BLL.Interfaces.Products;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.Products;

namespace GoalBean.BLL.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ProductDto>> GetAllAsync(
            bool availableOnly)
        {
            var products = await _repository
                .GetAllAsync(availableOnly);

            return products.Select(Map).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            return product == null ? null : Map(product);
        }

        public async Task<ProductResult> CreateAsync(
            ProductUpsertDto dto)
        {
            var error = await ValidateAsync(dto);

            if (error.HasValue)
                return new(Error: error);

            var product = new Product
            {
                Name = dto.Name.Trim(),
                PriceUSD = dto.PriceUSD,
                CategoryId = dto.CategoryId,
                IsAvailable = dto.IsAvailable
            };

            await _repository.AddAsync(product);
            await _repository.SaveChangesAsync();

            return new(Data: Map(product));
        }

        public async Task<ProductResult> UpdateAsync(
            int id, ProductUpsertDto dto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return new(Error: ProductError.NotFound);

            var error = await ValidateAsync(dto, id);

            if (error.HasValue)
                return new(Error: error);

            product.Name = dto.Name.Trim();
            product.PriceUSD = dto.PriceUSD;
            product.CategoryId = dto.CategoryId;
            product.IsAvailable = dto.IsAvailable;

            await _repository.SaveChangesAsync();

            return new(Data: Map(product));
        }

        public async Task<ProductResult> SetAvailabilityAsync(
            int id, bool isAvailable)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return new(Error: ProductError.NotFound);

            product.IsAvailable = isAvailable;

            await _repository.SaveChangesAsync();

            return new(Data: Map(product));
        }

        private async Task<ProductError?> ValidateAsync(
            ProductUpsertDto dto,
            int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                dto.Name.Trim().Length > 100)
            {
                return ProductError.InvalidName;
            }

            if (dto.PriceUSD < 0.01m ||
                dto.PriceUSD > 9999999999999999.99m ||
                decimal.Round(dto.PriceUSD, 2) != dto.PriceUSD)
            {
                return ProductError.InvalidPrice;
            }

            if (!await _repository.CategoryExistsAsync(
                dto.CategoryId))
            {
                return ProductError.CategoryNotFound;
            }

            if (await _repository.NameExistsAsync(
                dto.Name, dto.CategoryId, excludeId))
            {
                return ProductError.DuplicateName;
            }

            return null;
        }

        private static ProductDto Map(Product product)
        {
            return new ProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                PriceUSD = product.PriceUSD,
                IsAvailable = product.IsAvailable,
                CategoryId = product.CategoryId
            };
        }
    }
}