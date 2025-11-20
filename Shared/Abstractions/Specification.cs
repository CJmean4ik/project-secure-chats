using System.Linq.Expressions;
using Shared.Specifications;

namespace Shared.Abstractions;

public abstract class Specification<TEntity> where TEntity: Entity
{
    public abstract Expression<Func<TEntity, bool>> ToExpression();
    
    public abstract bool IsSatisfiedBy(TEntity entity);
    
    public Specification<TEntity> And(Specification<TEntity> specification) => new AndSpecification<TEntity>(this, specification);
    
    public Specification<TEntity> Or(Specification<TEntity> specification) => new OrSpecification<TEntity>(this, specification);

    public Specification<TEntity> Not() => new NotSpecification<TEntity>(this);
}