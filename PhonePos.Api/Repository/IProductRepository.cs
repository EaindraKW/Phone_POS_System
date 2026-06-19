using PhonePos.Api.Entities;

namespace PhonePos.Api.Repository;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id);
    Task<IEnumerable<Product>> SearchAsync(string? query, int limit = 50);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
    Task<int> GetLowStockCountAsync(int threshold = 5);
    Task<List<Product>> GetLowStockProductsAsync(int threshold = 5);
}