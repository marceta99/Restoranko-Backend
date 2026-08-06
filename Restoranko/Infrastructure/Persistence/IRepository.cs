using System.Linq.Expressions;

namespace Restoranko.Infrastructure.Persistence;

public interface IRepository<T> where T : class
{
    Task<T?> GetById(Guid id);
    Task Add(T entity);
    Task<T> AddAndReturn(T entity);
    Task AddRange(IEnumerable<T> entities);
    void Update(T entity);
    void UpdateRange(IEnumerable<T> entities);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
    Task<bool> Any(Expression<Func<T, bool>> predicate);

    Task<IList<T>> GetAll();
    Task<T?> GetFirstWhere(Expression<Func<T, bool>> predicate);
    Task<IList<T>> GetAllWhere(Expression<Func<T, bool>> predicate);

    Task<int> SaveChanges();
}
