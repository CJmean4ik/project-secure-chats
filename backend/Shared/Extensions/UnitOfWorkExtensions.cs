namespace Shared.Extensions;

using Shared.Errors;
using Shared.Result;
using Shared.UnitOfWork;

public static class UnitOfWorkExtensions
{
    public static async Task<Result> RunInTransactionAsync(
        this IUnitOfWork uow,
        Func<Task<Result>> func,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await uow.BeginTransactionAsync(cancellationToken);

            var result = await func();
            if (result.IsFailure)
            {
                await uow.RollbackTransactionAsync(cancellationToken);
                return result;
            }

            await uow.CommitTransactionAsync(cancellationToken);
            return result;
        }
        catch (Exception ex)
        {
            await uow.RollbackTransactionAsync(cancellationToken);
            return Result.Failure(
                ErrorBuilder.CreateServer(ex.Message, ex.StackTrace ?? "RunInTransactionAsync"));
        }
    }


    public static async Task<Result<T>> RunInTransactionAsync<T>(
        this IUnitOfWork uow,
        Func<Task<Result<T>>> func,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await uow.BeginTransactionAsync(cancellationToken);

            var result = await func();
            if (result.IsFailure)
            {
                await uow.RollbackTransactionAsync(cancellationToken);
                return result;
            }

            await uow.CommitTransactionAsync(cancellationToken);
            return result;
        }
        catch (Exception ex)
        {
            await uow.RollbackTransactionAsync(cancellationToken);
            return Result<T>.Failure(
                ErrorBuilder.CreateServer(ex.Message, ex.StackTrace ?? "RunInTransactionAsync"));
        }
    }
}