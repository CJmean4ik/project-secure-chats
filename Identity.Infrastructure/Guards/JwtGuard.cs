using Identity.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.Guards;

public class JwtGuard
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly GuardOptions _guardOptions;
    private readonly CookiesOptions _cookieOptions;
    public JwtGuard(IHttpContextAccessor httpContextAccessor, IOptions<GuardOptions> guardOptions, IOptions<CookiesOptions> cookieOptions)
    {
        _httpContextAccessor = httpContextAccessor;
        _guardOptions = guardOptions.Value;
        _cookieOptions = cookieOptions.Value;
    }
    
    public Result SetTokenInCookies(string token)
    { 
        var httpContext = _httpContextAccessor.HttpContext; 
        if(httpContext == null) return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося встановити токен в Cookies", "HttpContextAccessor не вдалося отримати поточний контекст"));
        
        var options = new CookieOptions
        {
            HttpOnly = _cookieOptions.UseHttpOnly,
            Secure = _cookieOptions.Secure,
            SameSite = Enum.Parse<SameSiteMode>(_cookieOptions.SameSite),
            Expires = DateTimeOffset.UtcNow.AddMinutes(_cookieOptions.Expires.JwtMinutes)
        };
        
        httpContext.Response.Cookies.Append(_guardOptions.JwtCookieName, token, options);
        return Result.Success();
    }
}