using System.Net;
using System.Security.Claims;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Encryption.CSRF;
using Identity.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;

namespace Identity.Infrastructure.Guards;

public class UserGuard
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IСsrfTokenGenerator _csrfGenerator;
    private readonly CookiesOptions _cookiesOptions;
    private readonly GuardOptions _guardOptions;
    public UserGuard(IHttpContextAccessor httpContextAccessor, IСsrfTokenGenerator csrfGenerator, IOptions<CookiesOptions> cookiesOptions,  IOptions<GuardOptions> guardOptions)
    {
        _httpContextAccessor = httpContextAccessor;
        _csrfGenerator = csrfGenerator;
        _cookiesOptions = cookiesOptions.Value;
        _guardOptions =  guardOptions.Value;
    }

    public Result<Guid> GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null) return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати ідентифікатор поточного користувача", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        
        var user = httpContext.User;
        var userId = user.FindFirst(ClaimTypes.NameIdentifier);
        
        if (userId == null) return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати ідентифікатор поточного користувача", "Ідентифікатор поточного користувача не був знайдений в запиті"));
        return Result<Guid>.Success(Guid.Parse(userId.Value));
    }
    
    public Result<DeviceFingerprint> GetCurrentUserDeviceFingerprint()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return Result<DeviceFingerprint>.Failure(ErrorBuilder.CreateInfrastructure(
                "Не вдалося отримати ідентифікатор пристрою поточного користувача",
                "HttpContextAccessor не зміг отримати HttpContext"));

        var cookie = httpContext.Request.Cookies[_guardOptions.DeviceIdName];
        var deviceId = string.IsNullOrWhiteSpace(cookie) ? Guid.Empty : Guid.Parse(cookie);
        
        if (deviceId == Guid.Empty)
            return Result<DeviceFingerprint>.Failure(ErrorBuilder.CreateInfrastructure(
                "Fingerprint не знайдено",
                "Не вдалося знайти ідентифікатор пристрою у запиті"));

        return CreateFingerprint(deviceId, httpContext);
    }

    public Result<DeviceFingerprint> GetOrCreateDeviceFingerprint()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return Result<DeviceFingerprint>.Failure(ErrorBuilder.CreateInfrastructure(
                "Не вдалося отримати ідентифікатор пристрою",
                "HttpContextAccessor не зміг отримати HttpContext"));

        var cookie = httpContext.Request.Cookies[_guardOptions.DeviceIdName]; 
        var deviceId = string.IsNullOrWhiteSpace(cookie) ? Guid.Empty : Guid.Parse(cookie);
        
        if (deviceId == Guid.Empty)
        {
            deviceId = Guid.NewGuid();
            httpContext.Response.Cookies.Append(
                _guardOptions.DeviceIdName,
                deviceId.ToString(),
                new CookieOptions
                {
                    SameSite = Enum.Parse<SameSiteMode>(_cookiesOptions.SameSite),
                    HttpOnly = _cookiesOptions.UseHttpOnly,
                    Secure = _cookiesOptions.Secure,
                    Expires = DateTime.UtcNow.AddDays(30)
                });
        }

        return CreateFingerprint(deviceId, httpContext);
    }
    
    public Result SetCsrfToken()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося встановити CSRF токен поточному користувачу", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        }
        var result = _csrfGenerator.GenerateHash();
        var hash = result.Value!;
        httpContext.Response.Cookies.Append(_guardOptions.CsrfTokenName, hash, new CookieOptions
        {
            SameSite = Enum.Parse<SameSiteMode>(_cookiesOptions.SameSite),
            HttpOnly = false,
            Secure = true,
            Expires = DateTimeOffset.UtcNow.AddHours(_cookiesOptions.Expires.CsrfTokenHours)
        });
        return Result.Success();
    }

    public Result ValidateCsrfToken()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Result.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати CSRF токен поточного користувача", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        }

        var tokenFromHeaderRaw = httpContext.Request.Headers[_guardOptions.CsrfTokenName].ToString();
        if (string.IsNullOrWhiteSpace(tokenFromHeaderRaw))
        {
            return Result.Failure(ErrorBuilder.CreateInfrastructure("CSRF токен відсутній в заголовках", "Перевірте наявність CSRF у Headers"));
        }

        var tokenFromCookieRaw = httpContext.Request.Cookies[_guardOptions.CsrfTokenName];
        if (string.IsNullOrWhiteSpace(tokenFromCookieRaw))
        {
            return Result.Failure(ErrorBuilder.CreateInfrastructure("CSRF токен відсутній в Cookies", "Перевірте наявність CSRF у Cookies"));
        }
        
        var tokenFromHeader = WebUtility.UrlDecode(tokenFromHeaderRaw);
        var tokenFromCookie = WebUtility.UrlDecode(tokenFromCookieRaw);

        var isValid = tokenFromCookie == tokenFromHeader;

        return isValid ? Result.Success() : Result.Failure(ErrorBuilder.CreateInfrastructure("Валідація CSRF не пройшла","CSRF токен в заголовках відрізняється від того що в Cookies"));
    }
    
    private Result<DeviceFingerprint> CreateFingerprint(Guid deviceId, HttpContext httpContext)
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = httpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "unknown";

        var deviceResult = DeviceFingerprint.Create(deviceId, ip, userAgent);
        if (deviceResult.IsFailure)
            return deviceResult.MapTo<DeviceFingerprint>();

        return Result<DeviceFingerprint>.Success(deviceResult.Value!);
    }
}