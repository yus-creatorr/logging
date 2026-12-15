using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class CategoryRepository(
    ApplicationDbContext applicationDbContext,
    ILogger<CategoryRepository> logger) : ICategoryRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    private readonly ILogger<CategoryRepository> _logger = logger;

    public async Task AddCategory(Category category)
    {
        _logger.LogInformation("Adding category {CategoryName} to database", category.Name);
        try
        {
            using var con = _context.Connection();
            con.Open();
            var sql = "insert into categories (name) values(@name)";
            await con.ExecuteAsync(sql, new { category.Name });
            _logger.LogInformation("Category {CategoryName} saved to database", category.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add category {CategoryName}", category.Name);
            throw;
        }
    }

    public async Task DelateCategory(int id)
    {
        _logger.LogInformation("Deleting category with ID {CategoryId} from database", id);
        try
        {
            using var con = _context.Connection();
            con.Open();
            var sql = "Delete from categories where id = @id";
            await con.ExecuteAsync(sql, new { id });
            _logger.LogInformation("Category with ID {CategoryId} deleted from database", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete category with ID {CategoryId}", id);
            throw;
        }
    }

    public async Task<List<Category>> GetCategories()
    {
        _logger.LogInformation("Reading categories from database");
        try
        {
            using var con = _context.Connection();
            con.Open();
            var sql = "select * from categories";
            var categories = await con.QueryAsync<Category>(sql);
            _logger.LogInformation("Read {CategoryCount} categories from database", categories.Count());
            return categories.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get categories from database");
            throw;
        }
    }

    public async Task<Category> GetCategpry(int id)
    {
        _logger.LogInformation("Reading category with ID {CategoryId} from database", id);
        try
        {
            using var con = _context.Connection();
            con.Open();
            var sql = "select * from categories where id = @id";
            var category = await con.QueryFirstOrDefaultAsync<Category>(sql, new { id });
            if (category == null)
            {
                _logger.LogWarning("Category with ID {CategoryId} was not found", id);
            }
            return category!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get category with ID {CategoryId}", id);
            throw;
        }
    }

    public async Task UpdateCategory(Category category)
    {
        _logger.LogInformation("Updating category with ID {CategoryId} in database", category.Id);
        try
        {
            using var conn = _context.Connection();
            conn.Open();
            var sql = "update categories set name = @name where id = @id";
            await conn.ExecuteAsync(sql, category);
            _logger.LogInformation("Category with ID {CategoryId} updated in database", category.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update category with ID {CategoryId}", category.Id);
            throw;
        }
    }
}
