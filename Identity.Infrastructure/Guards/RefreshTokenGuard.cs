using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.Guards;

public class RefreshTokenGuard
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly GuardOptions _guardOptions;
    private readonly CookiesOptions _cookieOptions;

    public RefreshTokenGuard(IHttpContextAccessor httpContextAccessor,
        IOptions<GuardOptions> guardOptions,
        IOptions<CookiesOptions> cookieOptions)
    {
        _httpContextAccessor = httpContextAccessor;
        _guardOptions = guardOptions.Value;
        _cookieOptions = cookieOptions.Value;
    }

    public Result SetTokenInCookies(string refreshToken)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return Result.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося встановити токен в Cookies", "HttpContext виявився пустим"));

        var options = new CookieOptions
        {
            HttpOnly = _cookieOptions.UseHttpOnly,
            Secure = _cookieOptions.Secure,
            SameSite = Enum.Parse<SameSiteMode>(_cookieOptions.SameSite),
            Expires = DateTimeOffset.UtcNow.AddDays(_cookieOptions.Expires.RefreshTokenDays)
        };

        httpContext.Response.Cookies.Append(_guardOptions.RefreshTokenName, refreshToken, options);
        return Result.Success();
    }

    public Result<string> GetTokenFromCookies()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return Result<string>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати токен з Cookies", "HttpContext виявився пустим"));

        if (httpContext.Request.Cookies.TryGetValue(_guardOptions.RefreshTokenName, out var token))
            return Result<string>.Success(token);

        return Result<string>.Failure(ErrorBuilder.CreateInfrastructure($"Не вдалося отримати токен {_guardOptions.RefreshTokenName}", "Cookies порожній"));
    }
}
