using Identity.Application.Contracts;
using Identity.Domain.Aggregates;
using Identity.Infrastructure.Context;
using Identity.Infrastructure.Guards;
using Microsoft.EntityFrameworkCore;
using Shared.Errors;
using Shared.Result;

namespace Identity.Application.Auth.Logout;

public class LogoutHandler : IQueryHandler<LogoutQuery, Result>
{
    private readonly UserGuard _userGuard;
    private readonly CookiesGuard _cookiesGuard;
    private readonly IdentityDbContext _context;

    public LogoutHandler(UserGuard userGuard, IdentityDbContext context, CookiesGuard cookiesGuard)
    {
        _userGuard = userGuard;
        _context = context;
        _cookiesGuard = cookiesGuard;
    }

    public async Task<Result> HandleAsync(LogoutQuery query, CancellationToken cancellationToken)
    {
        var userIdResult  = _userGuard.GetCurrentUserId();
        if (userIdResult.IsFailure)
        {
            return userIdResult;
        }
        var userId = userIdResult.Value;
        
        var fingerprintResult = _userGuard.GetCurrentUserDeviceFingerprint();
        if (fingerprintResult.IsFailure)
        {
            return fingerprintResult;
        }
        var fingerprint = fingerprintResult.Value!;
        
        var spec = User.Specs.GetByIdSpecification(userId);
        var user = await _context.Users
            .Where(spec.ToExpression())
            .Include(i => i.RefreshTokens)
            .FirstOrDefaultAsync(cancellationToken);
        
        if(user == null)
        {
            return Result.Failure(ErrorBuilder.CreateApplication("Не вдалося вийти з акаунту", "Не вдалося знайти користувач для виходу з акаунту"));
        }
        user.RevokeAllRefreshTokens(fingerprint.Fingerprint);

        await _context.SaveChangesAsync(cancellationToken);
        
        _cookiesGuard.RemoveJwtToken();
        _cookiesGuard.RemoveCsrfToken();
        _cookiesGuard.RemoveRefreshToken();
        
        return Result.Success();
    }
}