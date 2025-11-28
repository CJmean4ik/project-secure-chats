namespace Identity.Infrastructure.Options;

public class CookiesOptions
{
    public bool UseHttpOnly { get; set; }
    public bool Secure { get; set; }
    public string SameSite { get; set; }
    public ExpirationOptions Expires { get; set; } = new ExpirationOptions();
}

public class ExpirationOptions
{
    public int JwtMinutes { get; set; }
    public int RefreshTokenDays { get; set; }
    
    public int CsrfTokenHours { get; set; }
}