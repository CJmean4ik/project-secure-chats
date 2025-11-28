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
    private readonly IСsrfTokenHasher _сsrfTokenHasher;
    private readonly CookiesOptions _cookiesOptions;
    public UserGuard(IHttpContextAccessor httpContextAccessor, IСsrfTokenHasher сsrfTokenHasher, IOptions<CookiesOptions> cookiesOptions)
    {
        _httpContextAccessor = httpContextAccessor;
        _сsrfTokenHasher = сsrfTokenHasher;
        _cookiesOptions = cookiesOptions.Value;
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
        if (httpContext == null) return Result<DeviceFingerprint>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати ідентифікатор пристрою поточного користувача", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        var fingerprintClaim = httpContext.User.FindFirst("X-DEVICE_ID");
        
        var fingerprint = fingerprintClaim?.Value;
        if (string.IsNullOrWhiteSpace(fingerprint))
        {
            return Result<DeviceFingerprint>.Failure(ErrorBuilder.CreateInfrastructure("Fingerprint не знайдено", "Не вдалося знайти ідентифікатор пристрою у запиті"));
        }
        
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = httpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "unknown";
        var deviceResult = DeviceFingerprint.Create(fingerprint, ip, userAgent);
        
        if (deviceResult.IsFailure) return deviceResult.MapTo<DeviceFingerprint>();
        return Result<DeviceFingerprint>.Success(deviceResult.Value!);
    }

    public Result SetDeviceFingerprint()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося встановити ідентифікатор пристрою", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        }
        httpContext.Response.Cookies.Append("X-DEVICE_ID", Guid.NewGuid().ToString());
        return Result.Success();
    }

    public Result SetCsrfToken()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося встановити CSRF токен поточному користувачу", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        }
        var result = _сsrfTokenHasher.GenerateHash();
        var hash = result.Value!;
        httpContext.Response.Cookies.Append("X-CSRF-TOKEN", hash, new CookieOptions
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
            return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати CSRF токен поточного користувача", "HttpContextAccessor-у не вдалося отримати поточний контекст"));
        }
        
        var tokenFromHeader = httpContext.Request.Headers["X-CSRF-TOKEN"].ToString();
        if (string.IsNullOrWhiteSpace(tokenFromHeader)) return Result.Failure(ErrorBuilder.CreateInfrastructure("CSRF токен відсутній в запиті", "Не вдалося провалідувати CSRF токен. Перевірте наявність його в заголовках запиту"));
        
        var tokenFromCookies = httpContext.Request.Cookies["X-CSRF-TOKEN"];
        if (string.IsNullOrWhiteSpace(tokenFromHeader)) return Result.Failure(ErrorBuilder.CreateInfrastructure("CSRF токен відсутній в Cookies", "Не вдалося провалідувати CSRF токен. Перевірте наявність його в Cookies запиту"));
       
        var isValid = tokenFromCookies == tokenFromHeader;
        return isValid ? Result.Success() : Result.Failure(ErrorBuilder.CreateInfrastructure("Валідація CSRF не пройшла", "CSRF токен в заголовках відрізняється від того що в Cookies"));
    }
}