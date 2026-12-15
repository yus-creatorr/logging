using Domain.Models;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task AddCategory(Category category);
    Task UpdateCategory(Category category);
    Task DelateCategory(int id);
    Task<Category> GetCategpry(int id);
    Task<List<Category>> GetCategories();
}
