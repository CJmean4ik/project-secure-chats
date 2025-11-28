using System.Security.Cryptography;
using System.Text;
using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.RT;

public class RefreshTokenProvider : IRefreshTokenProvider
{
    public Result<string> GenerateRefreshToken(User user)
    {
        var salt = new byte[32];
        using var randomGenerator = RandomNumberGenerator.Create();
        randomGenerator.GetBytes(salt);
        
        string data = $"{user.Username}|{user.PasswordHash}|{user.Email.Mail}|{DateTime.UtcNow.Ticks}|{Convert.ToBase64String(salt)}";
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(data);
        var hash = sha256.ComputeHash(bytes);
        var token = Convert.ToBase64String(hash);
        return Result<string>.Success(token);
    }

    public Result ValidateCurrentRefreshToken(User user, DeviceFingerprint fingerprint)
    {
        var spec = RefreshToken.Specs.GetIsActiveSpecification();
        var allActiveTokens = user.RefreshTokens.Where(spec.IsSatisfiedBy).ToList();
        var allActiveTokensCount = allActiveTokens.Count();
        if (allActiveTokensCount == 0)
        {
            user.RevokeAllRefreshTokens(fingerprint.IpAddress);
            return Result.Failure(ErrorBuilder.CreateInfrastructure("Валідація токену не пройшла", "Юзер не має активного токена"));
        }
        if (allActiveTokensCount > 1)
        {
            user.RevokeAllRefreshTokens(fingerprint.IpAddress);
            return Result.Failure(ErrorBuilder.CreateInfrastructure("Валідація токену не пройшла", "Юзер має два активних токена"));
        }

        var token = allActiveTokens[0];
        if (token.IsExpired)
        {
            user.RevokeRefreshToken(token.Id, fingerprint.IpAddress);
            return Result.Failure(ErrorBuilder.CreateInfrastructure($"Refresh token {token.Id} минув", $"Токен користувача {user.Username} анульований"));
        }

        var result = token.CompareFingerprint(fingerprint);
        if (result.IsFailure)
        {
            user.RevokeRefreshToken(token.Id, fingerprint.IpAddress);
            return result;
        }

        if (!user.HasOneActiveRefreshTokenForFingerprint(fingerprint))
        {
            user.RevokeAllRefreshTokens(fingerprint.IpAddress);
            return Result.Failure(ErrorBuilder.CreateInfrastructure($"Валідація токену не пройшла", $"Декілька активних токенів для користувача {user.Username}"));
        }
        
        return Result.Success();
    }
}