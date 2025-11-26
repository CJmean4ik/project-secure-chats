using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.Guards;

public class UserGuard
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public UserGuard(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Result<Guid> GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати ідентифікатор поточного користувача", "HttpContextAccessor не вдалося отримати поточний контекст"));
        }
        var user = httpContext.User;
        var userId = user.FindFirst(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return Result<Guid>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося отримати ідентифікатор поточного користувача", "Ідентифікатор поточного користувача не був знайдений в запиті"));
        }
        
        return Result<Guid>.Success(Guid.Parse(userId.Value));
    }

    public Result ValidateCsrfToken()
    {
        var context = _httpContextAccessor.HttpContext!;

        var tokenFromHeader = context.Request.Headers["X-CSRF-TOKEN"].ToString();
        if (string.IsNullOrWhiteSpace(tokenFromHeader)) return Result.Failure(ErrorBuilder.CreateInfrastructure("CSRF токен відсутній в запиті", "Не вдалося провалідувати CSRF токен. Перевірте наявність його в заголовках запиту"));

        var tokenFromCookies = context.Request.Cookies["X-CSRF-TOKEN"];
        if (string.IsNullOrWhiteSpace(tokenFromHeader)) return Result.Failure(ErrorBuilder.CreateInfrastructure("CSRF токен відсутній в Cookies", "Не вдалося провалідувати CSRF токен. Перевірте наявність його в Cookies запиту"));

        var isValid = tokenFromCookies == tokenFromHeader;
        return isValid ? Result.Success() : Result.Failure(ErrorBuilder.CreateInfrastructure("Валідація CSRF не пройшла", "CSRF токен в заголовках відрізняється від того що в Cookies"));
    }
}