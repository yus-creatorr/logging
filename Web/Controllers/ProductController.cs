using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(
    IProductRepository productRepository,
    ILogger<ProductController> logger) : ControllerBase
{
    private readonly IProductRepository repository = productRepository;
    private readonly ILogger<ProductController> _logger = logger;

    [HttpGet]
    public async Task<List<Product>> GetProducts()
    {
        _logger.LogInformation("Getting all products");

        var products = await repository.GetProducts();

        _logger.LogInformation("Returned {ProductCount} products", products.Count);
        return products;
    }

    [HttpGet("{id:int}")]
    public async Task<Product> GetProduct(int id)
    {
        _logger.LogInformation("Getting product with ID {ProductId}", id);

        var product = await repository.GetProduct(id);

        return product;
    }

    [HttpPost]
    public async Task<IActionResult> AddCategoryAsync(Product product)
    {
        _logger.LogInformation("Adding product {ProductName}", product.Name);

        await repository.AddProduct(product);

        _logger.LogInformation("Product {ProductName} added successfully", product.Name);
        return Ok("Added new product.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delateproduct(int id)
    {
        _logger.LogInformation("Deleting product with ID {ProductId}", id);

        await repository.DelateProduct(id);

        _logger.LogInformation("Product with ID {ProductId} deleted successfully", id);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(Product product)
    {
        _logger.LogInformation("Updating product with ID {ProductId}", product.Id);

        await repository.UpdateProduct(product);

        _logger.LogInformation("Product with ID {ProductId} updated successfully", product.Id);
        return Ok();
    }
}
