using Restoranko.Shared;

namespace Restoranko.Infrastructure.Persistence;

public interface IUnitOfWork : IDisposable
{
    Task<Result> ExecuteInTransaction(Func<Task<Result>> action);
    Task<Result<T>> ExecuteInTransaction<T>(Func<Task<Result<T>>> action);
}
