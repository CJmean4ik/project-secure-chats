using Shared.Result;

namespace Identity.Infrastructure.Encryption.CSRF;

public interface IСsrfTokenGenerator
{
    public Result<string> GenerateHash();
}