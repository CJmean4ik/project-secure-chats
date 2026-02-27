using System.Linq.Expressions;
using Shared.Abstractions;

namespace Shared.Specifications;

public class AndSpecification<TEntity> : Specification<TEntity> where TEntity : Entity
{
    private readonly Specification<TEntity> _left;
    private readonly Specification<TEntity> _right;

    public AndSpecification(Specification<TEntity> left, Specification<TEntity> right)
    {
        _left = left;
        _right = right;
    }

    public override Expression<Func<TEntity, bool>> ToExpression()
    {
        var leftExpression = _left.ToExpression();
        var rightExpression = _right.ToExpression();
        var parameter = Expression.Parameter(typeof(TEntity));
        var bodyExpression = Expression.AndAlso( Expression.Invoke(leftExpression, parameter), Expression.Invoke(rightExpression, parameter));
        return Expression.Lambda<Func<TEntity, bool>>(bodyExpression, parameter);
    }

    public override bool IsSatisfiedBy(TEntity entity)
    {
        return _left.IsSatisfiedBy(entity) && _right.IsSatisfiedBy(entity);
    }
}