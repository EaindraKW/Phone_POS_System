using Microsoft.EntityFrameworkCore;
using PhonePos.Api.Data;
using PhonePos.Api.Entities;

namespace PhonePos.Api.Repository;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _ctx;
    public CustomerRepository(AppDbContext ctx) { _ctx = ctx; }

    public async Task<Customer?> GetByIdAsync(Guid id)
        => await _ctx.Customers.FindAsync(id);

    public async Task<IEnumerable<Customer>> SearchAsync(string? query, int limit = 50)
    {
        var q = _ctx.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(c => c.CustomerName.Contains(query) || c.PhoneNumber.Contains(query));
        return await q.Take(limit).ToListAsync();
    }

    public async Task AddAsync(Customer customer)
    {
        await _ctx.Customers.AddAsync(customer);
        await _ctx.SaveChangesAsync();
    }

    public async Task UpdateAsync(Customer customer)
    {
        _ctx.Customers.Update(customer);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _ctx.Customers.FindAsync(id);
        if (customer != null)
        {
            _ctx.Customers.Remove(customer);
            await _ctx.SaveChangesAsync();
        }
    }
}