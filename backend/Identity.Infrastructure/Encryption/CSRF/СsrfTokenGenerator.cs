using System.Security.Cryptography;
using Shared.Result;

namespace Identity.Infrastructure.Encryption.CSRF;

public class СsrfTokenGenerator : IСsrfTokenGenerator
{
    public Result<string> GenerateHash()
    {
        var bytes = new byte[16];
        using (var randomGenerator = RandomNumberGenerator.Create())
        {
            randomGenerator.GetBytes(bytes);
        }

        var hash = Convert.ToBase64String(bytes);
        return Result<string>.Success(hash);
    }
}