using Identity.Application.Contracts;

namespace Identity.Application.Auth.Login;

public class LoginCommand : ICommand
{
    public string? Username { get; set; }
    public string? Email    { get; set; }
    public string Password  { get; set; }
}