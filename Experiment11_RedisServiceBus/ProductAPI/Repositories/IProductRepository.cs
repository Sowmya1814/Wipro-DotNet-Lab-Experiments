using ProductAPI.Models;

namespace ProductAPI.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product> AddAsync(Product product);

    Task<bool> UpdateAsync(int id, Product product);

    Task<bool> DeleteAsync(int id);
}