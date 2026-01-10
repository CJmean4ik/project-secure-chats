using Identity.Application.Contracts;
using Shared.Commands;
using Shared.Result;

namespace Identity.Application.Auth.Login;

public class LoginCommand : ICommand<Result>
{
    public string Username { get; set; }
    public string Email    { get; set; }
    public string Password  { get; set; }
    
    public LoginCommand(string username, string email, string password)
    {
        Username = username;
        Email = email;
        Password = password;
    }
}