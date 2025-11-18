using Shared.Abstractions;
using Shared.Result;

namespace Shared.Repositories;

public interface IUpdateRepository<TEntity> where TEntity : Entity
{
    Task<Result<TEntity>> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default); 
}