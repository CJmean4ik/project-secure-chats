using System.Security.Cryptography;
using System.Text;
using Identity.Domain.Aggregates;
using Shared.Result;

namespace Identity.Infrastructure.Encryption.RefreshToken;

public class RefreshTokenGenerator : IRefreshTokenGenerator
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
}