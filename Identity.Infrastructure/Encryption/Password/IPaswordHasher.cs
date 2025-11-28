using Shared.Result;

namespace Identity.Infrastructure.Encryption.Password;

public interface IPaswordHasher
{
    
    public Result<string>  HashPassword(string password);
    public Result DoesPasswordMath(string password, string hashedPassword);
}