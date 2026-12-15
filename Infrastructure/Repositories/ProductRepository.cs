using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class ProductRepository(
    ApplicationDbContext applicationDbContext,
    ILogger<ProductRepository> logger) : IProductRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    private readonly ILogger<ProductRepository> _logger = logger;

    public async Task AddProduct(Product product)
    {
        _logger.LogInformation("Adding product {ProductName} to database", product.Name);
        try
        {
            using var conn = _context.Connection();
            conn.Open();
            var sql = "Insert into Products (Name,Price,CategoryId) values (@name,@price,@categoryId)";
            await conn.ExecuteAsync(sql, product);
            _logger.LogInformation("Product {ProductName} saved to database", product.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add product {ProductName}", product.Name);
            throw;
        }
    }

    public async Task DelateProduct(int id)
    {
        _logger.LogInformation("Deleting product with ID {ProductId} from database", id);
        try
        {
            using var conn = _context.Connection();
            conn.Open();
            var sql = "delete from products where Id = @id";
            await conn.ExecuteAsync(sql, new { id });
            _logger.LogInformation("Product with ID {ProductId} deleted from database", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete product with ID {ProductId}", id);
            throw;
        }
    }

    public async Task<Product> GetProduct(int id)
    {
        _logger.LogInformation("Reading product with ID {ProductId} from database", id);
        try
        {
            using var conn = _context.Connection();
            conn.Open();
            var sql = "select * from products where Id = @id";
            return await conn.QueryFirstOrDefaultAsync<Product>(sql, new { id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get product with ID {ProductId}", id);
            throw;
        }
    }

    public async Task<List<Product>> GetProducts()
    {
        _logger.LogInformation("Reading products from database");
        try
        {
            using var conn = _context.Connection();
            conn.Open();
            var sql = "select * from products";
            var products = await conn.QueryAsync<Product>(sql);
            _logger.LogInformation("Read {ProductCount} products from database", products.Count());
            return products.ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get products from database");
            throw;
        }
    }

    public async Task UpdateProduct(Product product)
    {
        _logger.LogInformation("Updating product with ID {ProductId} in database", product.Id);
        try
        {
            using var con = _context.Connection();
            con.Open();
            var sql = "update products set Name = @name, Price = @price, CategoryId = @categoryId where Id = @id";
            await con.ExecuteAsync(sql, product);
            _logger.LogInformation("Product with ID {ProductId} updated in database", product.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update product with ID {ProductId}", product.Id);
            throw;
        }
    }
}
