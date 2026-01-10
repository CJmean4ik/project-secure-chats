using Identity.Application.Contracts;
using Shared.Commands;
using Shared.Result;

namespace Identity.Application.Auth.RegisterUser;

public class RegisterUserCommand : ICommand<Result>
{
    public string Username            { get; set; }
    public string Password            { get; set; }
    public string Email               { get; set; }
    public string PublicKeyEncryption { get; set; }
    public string PublicKeySigning    { get; set; }
    public string FirstName           { get; set; }
    public string MiddleName          { get; set; }
    public string LastName            { get; set; }

    public RegisterUserCommand(string username, string password, string email, string publicKeyEncryption, string publicKeySigning, string firstName, string middleName, string lastName)
    {
        Username = username;
        Password = password;
        Email = email;
        PublicKeyEncryption = publicKeyEncryption;
        PublicKeySigning = publicKeySigning;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
    }
}