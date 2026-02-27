using System.Linq.Expressions;
using Identity.Domain.Entities;
using Shared.Abstractions;

namespace Identity.Domain.Specifications;

public class RefreshTokenByUserIdSpecification : Specification<RefreshToken>
{
    private readonly Guid _userId;
    
    public RefreshTokenByUserIdSpecification(Guid userId)
    {
        _userId = userId;
    }
    public override Expression<Func<RefreshToken, bool>> ToExpression()
    {
        return r => r.UserId == _userId;
    }
    
    public override bool IsSatisfiedBy(RefreshToken entity)
    {
        return entity.UserId == _userId;
    }
}