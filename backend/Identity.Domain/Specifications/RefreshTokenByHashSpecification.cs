using System.Linq.Expressions;
using Identity.Domain.Entities;
using Shared.Abstractions;

namespace Identity.Domain.Specifications;

public class RefreshTokenByHashSpecification : Specification<RefreshToken>
{
    private readonly string _hash;
    
    public RefreshTokenByHashSpecification(string hash)
    {
        _hash = hash;
    }
    public override Expression<Func<RefreshToken, bool>> ToExpression()
    {
        return r => r.TokenHash == _hash;
    }
    
    public override bool IsSatisfiedBy(RefreshToken entity)
    {
        return entity.TokenHash == _hash;
    }
}