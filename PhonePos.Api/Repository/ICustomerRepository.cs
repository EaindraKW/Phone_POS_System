using PhonePos.Api.Entities;

namespace PhonePos.Api.Repository;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id);
    Task<IEnumerable<Customer>> SearchAsync(string? query, int limit = 50);
    Task AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task DeleteAsync(Guid id);
}