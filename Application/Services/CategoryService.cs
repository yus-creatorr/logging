using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    ILogger<CategoryService> logger) : ICategoryService
{
    private readonly ICategoryRepository repository = categoryRepository;
    private readonly ILogger<CategoryService> _logger = logger;

    public async Task AddCategory(AddCategory category)
    {
        _logger.LogInformation("Creating category {CategoryName}", category.Name);
        var cate = new Category
        {
            Name = category.Name,
        };
        await repository.AddCategory(cate);
        _logger.LogInformation("Category {CategoryName} created", category.Name);
    }

    public async Task DelateCategory(int id)
    {
        _logger.LogInformation("Deleting category with ID {CategoryId}", id);
        await repository.DelateCategory(id);
    }

    public async Task<List<CategoryDto>> GetCategories()
    {
        _logger.LogInformation("Getting all categories");
        var categories = await repository.GetCategories();
        var res = categories.Select(x => new CategoryDto()
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        _logger.LogInformation("Returned {CategoryCount} categories", res.Count);
        return res;
    }

    public async Task<CategoryDto> GetCategpry(int id)
    {
        _logger.LogInformation("Getting category with ID {CategoryId}", id);
        var ca = await repository.GetCategpry(id);
        var cate = new CategoryDto
        {
            Id = ca.Id,
            Name = ca.Name
        };
        return cate;
    }

    public async Task UpdateCategory(CategoryDto category)
    {
        _logger.LogInformation("Updating category with ID {CategoryId}", category.Id);
        var cate = new Category
        {
            Id = category.Id,
            Name = category.Name
        };

        await repository.UpdateCategory(cate);
    }
}
