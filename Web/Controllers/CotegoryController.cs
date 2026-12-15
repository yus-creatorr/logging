using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(
    ICategoryRepository categoryRepository,
    ILogger<CategoriesController> logger) : ControllerBase
{
    private readonly ICategoryRepository repository = categoryRepository;
    private readonly ILogger<CategoriesController> _logger = logger;

    [HttpGet]
    public async Task<List<Category>> GetCategories()
    {
        _logger.LogInformation("Getting all categories");

        var categories = await repository.GetCategories();

        _logger.LogInformation("Returned {CategoryCount} categories", categories.Count);
        return categories;
    }

    [HttpGet("{id:int}")]
    public async Task<Category> GetCategoryAsync(int id)
    {
        _logger.LogInformation("Getting category with ID {CategoryId}", id);

        var category = await repository.GetCategpry(id);

        return category;
    }

    [HttpPost]
    public async Task<IActionResult> AddCategoryAsync(Category category)
    {
        _logger.LogInformation("Adding category {CategoryName}", category.Name);

        await repository.AddCategory(category);

        _logger.LogInformation("Category {CategoryName} added successfully", category.Name);
        return Ok("Added new category.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategoryAsync(int id)
    {
        _logger.LogInformation("Deleting category with ID {CategoryId}", id);

        await repository.DelateCategory(id);

        _logger.LogInformation("Category with ID {CategoryId} deleted successfully", id);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategoryAsync(Category category)
    {
        _logger.LogInformation("Updating category with ID {CategoryId}", category.Id);

        await repository.UpdateCategory(category);

        _logger.LogInformation("Category with ID {CategoryId} updated successfully", category.Id);
        return Ok();
    }
}
