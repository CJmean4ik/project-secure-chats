using Identity.Domain.Aggregates;
using Shared.Result;

namespace Identity.Infrastructure.RT;

public interface IRefreshTokenProvider
{
    Result<string> GenerateRefreshToken(User user);
}