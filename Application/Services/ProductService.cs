using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ProductService(
    IProductRepository productRepository,
    ILogger<ProductService> logger) : IProductService
{
    private readonly IProductRepository repository = productRepository;
    private readonly ILogger<ProductService> _logger = logger;

    public async Task AddProduct(AddProduct product)
    {
        _logger.LogInformation("Creating product {ProductName}", product.Name);
        var prod = new Product
        {
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        await repository.AddProduct(prod);
        _logger.LogInformation("Product {ProductName} created", product.Name);
    }

    public async Task DelateProduct(int id)
    {
        _logger.LogInformation("Deleting product with ID {ProductId}", id);
        await repository.DelateProduct(id);
    }

    public async Task<ProductDto> GetProduct(int id)
    {
        _logger.LogInformation("Getting product with ID {ProductId}", id);
        var product = await repository.GetProduct(id);
        var productdto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        return productdto;
    }

    public async Task<List<ProductDto>> GetProducts()
    {
        _logger.LogInformation("Getting all products");
        var products = await repository.GetProducts();
        var result = products.Select(x => new ProductDto()
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            CategoryId = x.CategoryId
        }).ToList();
        _logger.LogInformation("Returned {ProductCount} products", result.Count);
        return result;
    }

    public async Task UpdateProduct(ProductDto product)
    {
        _logger.LogInformation("Updating product with ID {ProductId}", product.Id);
        var prod = new Product
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        await repository.UpdateProduct(prod);
    }
}
