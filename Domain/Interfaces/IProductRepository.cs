using Domain.Models;

namespace Domain.Interfaces;

public interface IProductRepository
{
    Task AddProduct(Product product);
    Task UpdateProduct(Product product);
    Task DelateProduct(int id);
    Task<Product> GetProduct(int id);
    Task<List<Product>> GetProducts();
}
