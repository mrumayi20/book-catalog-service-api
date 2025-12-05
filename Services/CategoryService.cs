using System;
using System.Threading.Tasks;
using BookCatalogService.DTOs;
using BookCatalogService.Repositories;

namespace BookCatalogService.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Category name is required");

            var category = new Category
            {
                Name = dto.Name
            };

            category = await _repo.AddAsync(category);

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        //get all categories
        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _repo.GetAllAsync();
            var result = new List<CategoryDto>();

            foreach (var c in categories)
            {
                result.Add(new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                });
            }

            return result;
        }

        // get category by id (or null)
        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null) return null;

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

    }
}
