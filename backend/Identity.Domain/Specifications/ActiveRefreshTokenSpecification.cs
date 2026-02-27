using System.Linq.Expressions;
using Identity.Domain.Entities;
using Shared.Abstractions;

namespace Identity.Domain.Specifications;

public class ActiveRefreshTokenSpecification : Specification<RefreshToken>
{
    public override Expression<Func<RefreshToken, bool>> ToExpression()
    {
        return r => r.RevokedAt == null && r.RevokedByDeviceId == null && DateTime.UtcNow <= r.ExpiresAt;
    }

    public override bool IsSatisfiedBy(RefreshToken entity)
    {
        return entity.IsActive;
    }
}