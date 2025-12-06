using Identity.Application.Contracts;
using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Infrastructure.Context;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.Errors;
using Shared.Result;
using Shared.UnitOfWork;

namespace Identity.Application.Auth.Logout;

public class LogoutHandler : IQueryHandler<LogoutQuery, Result>
{
    private readonly UserGuard _userGuard;
    private readonly CookiesGuard _cookiesGuard;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    public LogoutHandler(UserGuard userGuard, CookiesGuard cookiesGuard, IUnitOfWork unitOfWork, IUserRepository userRepository)
    {
        _userGuard = userGuard;
        _cookiesGuard = cookiesGuard;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(LogoutQuery request, CancellationToken cancellationToken)
    {
        return await HandleAsync(request, cancellationToken);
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
        
        var userResult = await _userRepository.GetUserWithRefreshTokenBySpecAsync(spec, RefreshToken.Specs.GetIsActiveSpecification(), cancellationToken);
        
        if(userResult.IsFailure)
        {
            return Result.Failure(ErrorBuilder.CreateApplication("Не вдалося вийти з акаунту", "Не вдалося знайти користувач для виходу з акаунту"));
        }

        var user = userResult.Value!;
        user.RevokeAllRefreshTokens(fingerprint.Fingerprint);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        _cookiesGuard.RemoveJwtToken();
        _cookiesGuard.RemoveCsrfToken();
        _cookiesGuard.RemoveRefreshToken();
        
        return Result.Success();
    }
}