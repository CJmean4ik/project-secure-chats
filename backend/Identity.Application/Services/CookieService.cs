using Identity.Domain.Aggregates;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.JWT;
using Identity.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Shared.Result;

namespace Identity.Application.Services;

public class CookieService
{
    private readonly CookiesGuard _cookiesGuard;
    private readonly UserGuard _userGuard;
    private readonly IJwtProvider<User> _jwtProvider;
    private readonly CookiesOptions _cookiesOptions;

    public CookieService(CookiesGuard cookiesGuard, UserGuard userGuard, IJwtProvider<User> jwtProvider, IOptions<CookiesOptions> cookiesOptions)
    {
        _cookiesGuard = cookiesGuard;
        _userGuard = userGuard;
        _jwtProvider = jwtProvider;
        _cookiesOptions = cookiesOptions.Value;
    }

    public Result InitializeAuthenticationTokens(User user, out string jwtToken, out string refreshToken)
    {
        jwtToken = string.Empty;
        refreshToken = string.Empty;
        
        var getFingerprintResult = _userGuard.GetOrCreateDeviceFingerprint();
        if (getFingerprintResult.IsFailure)
        {
            return getFingerprintResult;
        }
        var fingerprint = getFingerprintResult.Value!;
        
        var jwtTokenResult = _jwtProvider.GenerateAccessToken(user);
        if (jwtTokenResult.IsFailure)
        {
            return jwtTokenResult;
        }
        jwtToken = jwtTokenResult.Value!;
        
        var refreshTokenResult = _jwtProvider.GenerateRefreshToken(user);
        if (refreshTokenResult.IsFailure)
        {
            return refreshTokenResult;
        }
        refreshToken = refreshTokenResult.Value!;
        
        var refreshTokenExpires = DateTime.UtcNow.AddDays(_cookiesOptions.Expires.RefreshTokenDays);
        
        var refreshResult = user.RevokeAllRefreshTokens(fingerprint.Fingerprint);
        if(refreshResult.IsFailure)
        {
            return refreshResult;
        }
        
        var result = user.CreateRefreshToken(refreshToken, fingerprint, refreshTokenExpires);
        if (result.IsFailure)
        {
            return result;
        }

        return Result.Success();
    }

    public Result SetAuthenticationTokensInCookies(string jwtToken, string refreshToken)
    {
        var setCsrfTokenResult = _userGuard.SetCsrfToken();
        if (setCsrfTokenResult.IsFailure)
        {
            return setCsrfTokenResult;
        }
        
        var setJwtTokenResult = _cookiesGuard.SetJwtToken(jwtToken);
        if (setJwtTokenResult.IsFailure)
        {
            return setJwtTokenResult;
        }
        
        var setRefreshTokenResult = _cookiesGuard.SetRefreshToken(refreshToken);
        if (setRefreshTokenResult.IsFailure)
        {
            return setRefreshTokenResult;
        }

        return Result.Success();
    }
}