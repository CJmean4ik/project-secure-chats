namespace Shared.Repositories;

public interface IDeleteRepository
{
    Task<Result.Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}