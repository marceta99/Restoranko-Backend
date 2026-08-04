using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Restoranko.Shared;

namespace Restoranko.Infrastructure.Persistence;

public class Repository<T>(RestorankoDbContext dbContext) : IRepository<T> where T : class
{
    protected readonly RestorankoDbContext DbContext = dbContext;
    protected readonly DbSet<T> DbSet = dbContext.Set<T>();

    public virtual async Task<T?> GetById(Guid id) => await DbSet.FindAsync(id);

    public virtual async Task Add(T entity) => await DbSet.AddAsync(entity);

    public virtual async Task<T> AddAndReturn(T entity)
    {
        var entry = await DbSet.AddAsync(entity);
        return entry.Entity;
    }

    public virtual async Task AddRange(IEnumerable<T> entities) => await DbSet.AddRangeAsync(entities);

    public virtual void Update(T entity) => DbSet.Update(entity);

    public virtual void UpdateRange(IEnumerable<T> entities) => DbSet.UpdateRange(entities);

    public virtual void Remove(T entity) => DbSet.Remove(entity);

    public virtual void RemoveRange(IEnumerable<T> entities) => DbSet.RemoveRange(entities);

    public virtual async Task<bool> Any(Expression<Func<T, bool>> predicate) => await DbSet.AnyAsync(predicate);

    public virtual async Task<IList<T>> GetAll() => await DbSet.ToListAsync();

    public virtual async Task<T?> GetFirstWhere(Expression<Func<T, bool>> predicate) =>
        await DbSet.FirstOrDefaultAsync(predicate);

    public virtual async Task<IList<T>> GetAllWhere(Expression<Func<T, bool>> predicate) =>
        await DbSet.Where(predicate).ToListAsync();

    public virtual async Task<int> SaveChanges() => await DbContext.SaveChangesAsync();
}
