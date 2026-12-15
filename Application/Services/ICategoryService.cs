using Application.DTOs;

namespace Application.Services;

public interface ICategoryService
{
    Task AddCategory(AddCategory category);
    Task UpdateCategory(CategoryDto category);
    Task DelateCategory(int id);
    Task<CategoryDto> GetCategpry(int id);
    Task<List<CategoryDto>> GetCategories();
}
