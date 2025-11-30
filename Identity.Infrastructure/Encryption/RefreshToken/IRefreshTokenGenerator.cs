using Identity.Domain.Aggregates;
using Shared.Result;

namespace Identity.Infrastructure.Encryption.RefreshToken;

public interface IRefreshTokenGenerator
{
    Result<string> GenerateRefreshToken(User user);
}