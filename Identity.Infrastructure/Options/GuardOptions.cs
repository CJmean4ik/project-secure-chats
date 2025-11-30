namespace Identity.Infrastructure.Options;

public class GuardOptions
{
    public string JwtCookieName { get; set; }
    public string RefreshTokenName { get; set; }
    
    public string CsrfTokenName { get; set; }
    
    public string DeviceIdName { get; set; }
}