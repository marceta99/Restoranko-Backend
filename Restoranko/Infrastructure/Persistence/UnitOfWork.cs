using Restoranko.Shared;

namespace Restoranko.Infrastructure.Persistence;

public sealed class UnitOfWork(RestorankoDbContext dbContext) : IUnitOfWork
{
    public async Task<Result> ExecuteInTransaction(Func<Task<Result>> action)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var result = await action();
            if (!result.IsSuccess)
            {
                await transaction.RollbackAsync();
                return result;
            }

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return Error.Unexpected("Transaction.Failed", ex.Message);
        }
    }

    public async Task<Result<T>> ExecuteInTransaction<T>(Func<Task<Result<T>>> action)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var result = await action();
            if (!result.IsSuccess)
            {
                await transaction.RollbackAsync();
                return result;
            }

            await dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return Error.Unexpected("Transaction.Failed", ex.Message);
        }
    }

    public void Dispose() => dbContext.Dispose();
}
