namespace Identity.Infrastructure.Options;

public class GuardOptions
{
    public string JwtCookieName { get; set; }
    public string RefreshTokenName { get; set; }
    
    public GuardOptions(string jwtCookieName, string refreshTokenName)
    {
        JwtCookieName = jwtCookieName;
        RefreshTokenName = refreshTokenName;
    }
}