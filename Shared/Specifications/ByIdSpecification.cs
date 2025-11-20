using System.Linq.Expressions;
using Shared.Abstractions;

namespace Shared.Specifications;

public class ByIdSpecification<TEntity> : Specification<TEntity> where TEntity : Entity
{
    private readonly Guid _userId;
    
    public ByIdSpecification(Guid userId)
    {
        _userId = userId;
    }

    public override Expression<Func<TEntity, bool>> ToExpression()
    {
        return r => r.Id == _userId;
    }

    public override bool IsSatisfiedBy(TEntity entity)
    {
        return entity.Id == _userId;
    }
}