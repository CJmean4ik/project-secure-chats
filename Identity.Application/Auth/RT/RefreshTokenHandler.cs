using Identity.Application.Contracts;
using Identity.Application.Services;
using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Repositories;
using Shared.Commands;
using Shared.Extensions;
using Shared.Result;
using Shared.UnitOfWork;

namespace Identity.Application.Auth.RT;

public class RefreshTokenHandler : ICommandHandler<RefreshTokenCommand, Result>
{
    private readonly UserGuard _userGuard;
    private readonly CookiesGuard _cookiesGuard;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly CookieService _cookieService;

    public RefreshTokenHandler(CookiesGuard cookiesGuard, UserGuard userGuard, IUnitOfWork unitOfWork, IUserRepository userRepository, CookieService cookieService)
    {
        _cookiesGuard = cookiesGuard;
        _userGuard = userGuard;
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _cookieService = cookieService;
    }

    public async Task<Result> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenResult = _cookiesGuard.GetRefreshToken();
        if (tokenResult.IsFailure)
        {
            return tokenResult;
        }
        
        var userIdResult = _userGuard.GetCurrentUserId();
        if (userIdResult.IsFailure)
        {
            return userIdResult;
        }
        
        var oldRefreshToken = tokenResult.Value!;
        var userId = userIdResult.Value;
        var userResult = await _userRepository.GetUserWithRefreshTokenBySpecAsync(User.Specs.GetByIdSpecification(userId), RefreshToken.Specs.GetByHasSpecification(oldRefreshToken), cancellationToken);
        if (userResult.IsFailure)
        {
            return userResult;
        }

        var fingerprintResult = _userGuard.GetCurrentUserDeviceFingerprint();
        if (fingerprintResult.IsFailure)
        {
            return fingerprintResult;
        }
        var fingerprint = fingerprintResult.Value!;
        var user = userResult.Value!;
        
        var validationResult = user.ValidateCurrentRefreshToken(fingerprint);
        if (validationResult.IsFailure)
        {
            user.RevokeAllRefreshTokens(fingerprint.Fingerprint);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            RemoveTokensFromCookies();
            return validationResult;
        }

        var initializeResult = _cookieService.InitializeAuthenticationTokens(user, out string jwtToken, out string refreshToken);
        if (initializeResult.IsFailure)
        {
            return initializeResult;
        }

        var rotateResult = user.RotateRefreshToken(oldRefreshToken, refreshToken, fingerprint.Fingerprint);
        if (rotateResult.IsFailure)
        {
            return rotateResult;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        var setResult = _cookieService.SetAuthenticationTokensInCookies(jwtToken, refreshToken);
        if (setResult.IsFailure)
        {
            return setResult;
        }
        
        return Result.Success();
    }

    private void RemoveTokensFromCookies()
    {
        _cookiesGuard.RemoveCsrfToken();
        _cookiesGuard.RemoveRefreshToken();
        _cookiesGuard.RemoveJwtToken();
    }
}