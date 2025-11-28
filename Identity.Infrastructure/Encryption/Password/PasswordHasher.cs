using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.Encryption.Password;

public class PasswordHasher : IPaswordHasher
{
    private readonly string _additionalSalt;

    public PasswordHasher()
    {
        _additionalSalt = "&23^5Sar^E-3F!s1~2[Pp]";
    }

    public Result<string> HashPassword(string password)
    {
        string passwordWithSalt = password + _additionalSalt;
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(passwordWithSalt);
        return Result<string>.Success(hashedPassword);
    }

    public Result DoesPasswordMath(string enteredPassword,  string hashedPassword)
    {
        enteredPassword += _additionalSalt;
        bool isMatch = BCrypt.Net.BCrypt.Verify(enteredPassword, hashedPassword);
        return isMatch ? Result.Success() : Result.Failure(ErrorBuilder.CreateInfrastructure("Пароль не пройшов верифікацію", "Паролі не співпадають!"));
    }
}