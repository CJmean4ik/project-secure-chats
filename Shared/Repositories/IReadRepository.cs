using Shared.Abstractions;
using Shared.Result;

namespace Shared.Repositories;

public interface IReadRepository<TEntity> where TEntity : Entity
{
    Task<Result<int>>           GetCountBySpecAsync(Specification<TEntity> specification, CancellationToken cancellationToken = default);
    Task<Result<List<TEntity>>> GetListBySpecAsync(Specification<TEntity> specification, CancellationToken cancellationToken = default);
    Task<Result<TEntity>>       GetBySpecification(TEntity entity, CancellationToken cancellationToken = default);
}