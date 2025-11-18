using Shared.Abstractions;
using Shared.Result;

namespace Shared.Repositories;

public interface IAddRepository<TEntity> where TEntity : Entity
{
    Task<Result<Guid>> CreateAsync(TEntity entity, CancellationToken cancellationToken = default); 
}