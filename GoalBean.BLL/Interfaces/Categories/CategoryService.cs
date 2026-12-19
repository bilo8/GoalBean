using GoalBean.BLL.DTOs.Categories;
using GoalBean.BLL.Interfaces.Categories;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.Categories;

namespace GoalBean.BLL.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();

            return categories.Select(Map).ToList();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            return category == null ? null : Map(category);
        }

        public async Task<CategoryResult> CreateAsync(
            CategoryUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                dto.Name.Trim().Length > 100)
            {
                return new(Error: CategoryError.InvalidName);
            }

            string name = dto.Name.Trim();

            if (await _repository.NameExistsAsync(name))
                return new(Error: CategoryError.DuplicateName);

            var category = new Category
            {
                Name = name
            };

            await _repository.AddAsync(category);
            await _repository.SaveChangesAsync();

            return new(Data: Map(category));
        }

        public async Task<CategoryResult> UpdateAsync(
            int id, CategoryUpsertDto dto)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return new(Error: CategoryError.NotFound);

            if (string.IsNullOrWhiteSpace(dto.Name) ||
                dto.Name.Trim().Length > 100)
            {
                return new(Error: CategoryError.InvalidName);
            }

            string name = dto.Name.Trim();

            if (await _repository.NameExistsAsync(name, id))
                return new(Error: CategoryError.DuplicateName);

            category.Name = name;

            await _repository.SaveChangesAsync();

            return new(Data: Map(category));
        }

        public async Task<CategoryResult> DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return new(Error: CategoryError.NotFound);

            if (await _repository.HasProductsAsync(id))
                return new(Error: CategoryError.HasProducts);

            _repository.Remove(category);

            await _repository.SaveChangesAsync();

            return new();
        }

        private static CategoryDto Map(Category category)
        {
            return new CategoryDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name
            };
        }
    }
}