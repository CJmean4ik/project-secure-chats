using Identity.Domain.Aggregates;
using Shared.Result;

namespace Identity.Infrastructure.JWT;

public interface IJwtProvider<TUser> where TUser : User
{
    Result<string> GenerateAccessToken(TUser user);
    
    Result<string> GenerateRefreshToken(TUser user);
}