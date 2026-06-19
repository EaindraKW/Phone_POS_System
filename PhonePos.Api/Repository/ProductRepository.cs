using Microsoft.EntityFrameworkCore;
using PhonePos.Api.Data;
using PhonePos.Api.Entities;

namespace PhonePos.Api.Repository;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _ctx;
    public ProductRepository(AppDbContext ctx) { _ctx = ctx; }

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _ctx.Products.FindAsync(id);

    public async Task<IEnumerable<Product>> SearchAsync(string? query, int limit = 50)
    {
        var q = _ctx.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(p => p.ProductCode.Contains(query) || p.ProductName.Contains(query) || p.Brand.Contains(query) || p.Model.Contains(query));
        return await q.Take(limit).ToListAsync();
    }

    public async Task AddAsync(Product product)
    {
        await _ctx.Products.AddAsync(product);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _ctx.Products.Update(product);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _ctx.Products.FindAsync(id);
        if (product != null)
        {
            _ctx.Products.Remove(product);
            await _ctx.SaveChangesAsync();
        }
    }

    public async Task<int> GetLowStockCountAsync(int threshold = 5)
        => await _ctx.Products.CountAsync(p => p.StockQuantity <= threshold);

    public async Task<List<Product>> GetLowStockProductsAsync(int threshold = 5)
        => await _ctx.Products.Where(p => p.StockQuantity <= threshold).ToListAsync();
}