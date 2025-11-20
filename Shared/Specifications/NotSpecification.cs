using System.Linq.Expressions;
using Shared.Abstractions;

namespace Shared.Specifications;

public class NotSpecification<TEntity> : Specification<TEntity> where TEntity : Entity
{
    private readonly Specification<TEntity> _inner;

    public NotSpecification(Specification<TEntity> inner)
    {
        _inner = inner;
    }

    public override Expression<Func<TEntity, bool>> ToExpression()
    {
        var innerExpression = _inner.ToExpression();
        var parameter = Expression.Parameter(typeof(TEntity));
        var bodyExpression = Expression.Not(Expression.Invoke(innerExpression, parameter));
        return Expression.Lambda<Func<TEntity, bool>>(bodyExpression, parameter);
    }

    public override bool IsSatisfiedBy(TEntity entity)
    {
       return !_inner.IsSatisfiedBy(entity);
    }
}