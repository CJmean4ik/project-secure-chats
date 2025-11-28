using Shared.Result;

namespace Identity.Infrastructure.Encryption.CSRF;

public interface IСsrfTokenHasher
{
    public Result<string> GenerateHash();
}