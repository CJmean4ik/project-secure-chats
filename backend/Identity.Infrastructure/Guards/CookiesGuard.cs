using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.Guards;

public class CookiesGuard
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly GuardOptions _guardOptions;
    private readonly CookiesOptions _cookieOptions;
    
    public CookiesGuard(IHttpContextAccessor httpContextAccessor, IOptions<GuardOptions> guardOptions, IOptions<CookiesOptions> cookieOptions)
    {
        _httpContextAccessor = httpContextAccessor;
        _guardOptions = guardOptions.Value;
        _cookieOptions = cookieOptions.Value;
    }

    public Result SetJwtToken(string token) => SetTokenInCookies(token, _guardOptions.JwtCookieName, DateTimeOffset.UtcNow.AddMinutes(_cookieOptions.Expires.JwtMinutes));
    
    public Result SetRefreshToken(string token) => SetTokenInCookies(token, _guardOptions.RefreshTokenName, DateTimeOffset.UtcNow.AddDays(_cookieOptions.Expires.RefreshTokenDays));
    
    public Result RemoveJwtToken() => RemoveCookie(_guardOptions.JwtCookieName);
    
    public Result RemoveRefreshToken() => RemoveCookie(_guardOptions.RefreshTokenName);

    public Result RemoveCsrfToken() => RemoveCookie(_guardOptions.CsrfTokenName);

    public Result<string> GetRefreshToken() => GetFromCookieName(_guardOptions.RefreshTokenName);
    
    private Result<string> GetFromCookieName(string cookieName)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if(httpContext == null)
        {
            return Result<string>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати Cookies", "HttpContextAccessor не вдалося отримати поточний контекст"));
        }

        var value =  httpContext.Request.Cookies[cookieName] ?? string.Empty;

        if (value == string.Empty)
        {
            return Result<string>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося знайти Cookies", $"Не вдалося знайти значення за назвою cookie {cookieName}"));
        }
        
        return Result<string>.Success(value);
    }
    
    private Result RemoveCookie(string cookieName)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return Result.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося видалити cookie", "HttpContextAccessor не вдалося отримати поточний контекст"));
        
        httpContext.Response.Cookies.Delete(cookieName);
        return Result.Success();
    }
    
    private Result SetTokenInCookies(string token, string cookieName, DateTimeOffset expires)
    { 
        var httpContext = _httpContextAccessor.HttpContext; 
        if(httpContext == null) return Result.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося встановити токен в Cookies", "HttpContextAccessor не вдалося отримати поточний контекст"));

        if (!Enum.TryParse<SameSiteMode>(_cookieOptions.SameSite, out var sameSite)) sameSite = SameSiteMode.Strict; 
        
        var options = new CookieOptions
        {
            HttpOnly = _cookieOptions.UseHttpOnly,
            Secure = _cookieOptions.Secure,
            SameSite = sameSite,
            Expires = expires
        };
        
        httpContext.Response.Cookies.Append(cookieName, token, options);
        return Result.Success();
    }
}