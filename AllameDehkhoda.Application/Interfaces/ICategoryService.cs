using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategoryAsync();
        Task<CategoryDTO> GetCategoryById(int id);
        Task<string> GetCategoryNameById(int id);
    }
}
