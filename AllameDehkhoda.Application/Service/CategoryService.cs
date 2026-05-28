using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.Interfaces;
using AllameDehkhoda.Domain.Entities;
using AllameDehkhoda.Domain.Interfacies;

namespace AllameDehkhoda.Application.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDTO>> GetAllCategoryAsync()
        {
            List<Category> categories = await _categoryRepository.GetAllAsync();
            return categories.Select(c => new CategoryDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
            }).ToList();
        }

        public async Task<CategoryDTO> GetCategoryById(int id)
        {
            Category category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return null;
            else
                return new CategoryDTO
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                };
        }

        public async Task<string> GetCategoryNameById(int id)
        {
            Category category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return null;
            else
                return category.Name;
        }
    }
}
