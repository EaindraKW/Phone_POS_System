using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using PhonePos.Api.Data;

namespace PhonePos.Api.Repository;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _ctx;
    protected readonly DbSet<T> _set;

    public Repository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = _ctx.Set<T>();
    }

    public virtual async Task<T?> GetAsync(Guid id) => await _set.FindAsync(id);

    public virtual async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate == null ? await _set.ToListAsync() : await _set.Where(predicate).ToListAsync();

    public virtual async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public virtual void Update(T entity) => _set.Update(entity);

    public virtual void Remove(T entity) => _set.Remove(entity);

    public virtual Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
}