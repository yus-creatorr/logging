using Application.DTOs;

namespace Application.Services;

public interface IProductService
{
    Task AddProduct(AddProduct product);
    Task UpdateProduct(ProductDto product);
    Task DelateProduct(int id);
    Task<ProductDto> GetProduct(int id);
    Task<List<ProductDto>> GetProducts();
}
