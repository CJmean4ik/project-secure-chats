using Identity.Application.Contracts;
using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Encryption.Password;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.JWT;
using Identity.Infrastructure.Options;
using Identity.Infrastructure.Repositories;
using Microsoft.Extensions.Options;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;
using Shared.UnitOfWork;

namespace Identity.Application.Auth.Login;

public class LoginHandler : ICommandHandler<LoginCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IPaswordHasher _passwordHasher;
    private readonly UserGuard _userGuard;
    private readonly IJwtProvider<User> _jwtProvider;
    private readonly CookiesGuard _cookiesGuard;
    private readonly CookiesOptions _cookiesOptions;
    private readonly IUnitOfWork _unitOfWork;

    public LoginHandler(IPaswordHasher passwordHasher, 
        UserGuard userGuard,
        IJwtProvider<User> jwtProvider,
        IOptions<CookiesOptions> cookiesOptions, CookiesGuard cookiesGuard,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
        _cookiesGuard = cookiesGuard;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _cookiesOptions = cookiesOptions.Value;
        _userGuard = userGuard;
    }

    public async Task<Result> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var userResult  = await GetUserByUsernameOrEmailAsync(command, cancellationToken);
        if (userResult.IsFailure) return userResult;
        
        var user = userResult.Value!;
        var mathResult = _passwordHasher.DoesPasswordMath(command.Password, user.PasswordHash);
        if (mathResult.IsFailure) return mathResult;
        
        var initResult = InitializeAuthenticationTokens(user, out var jwtToken, out var refreshToken);
        if (initResult.IsFailure) return initResult;
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        var setResult = SetAuthenticationTokensInCookies(jwtToken, refreshToken);
        if (setResult.IsFailure) return setResult;
        
        return Result.Success();
    }

    private Result SetAuthenticationTokensInCookies(string jwtToken, string refreshToken)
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

    private Result InitializeAuthenticationTokens(User user, out string jwtToken, out string refreshToken)
    {
        jwtToken = null;
        refreshToken = null;
        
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

    private async Task<Result<User>> GetUserByUsernameOrEmailAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        Specification<User>? spec = null;
        if (!string.IsNullOrWhiteSpace(command.Email))
        {
            var email = Email.Create(command.Email);
            if (email.IsFailure) return email.MapTo<User>();
            spec = User.Specs.GetByEmailSpecification(email.Value!);
        }
        if (!string.IsNullOrWhiteSpace(command.Username))
        {
            spec = User.Specs.GetUsernameSpecification(command.Username);
        }
        if (spec == null)
        {
            return Result<User>.Failure(ErrorBuilder.CreateApplication("Не вдалося залогінитись", "Не вдалося отримати юзера по username або email"));
        }
        
        var userResult = await _userRepository.GetUserWithRefreshTokenBySpecAsync(spec, RefreshToken.Specs.GetIsActiveSpecification(), cancellationToken);
        if (userResult.IsFailure)
        {
            return Result<User>.Failure(ErrorBuilder.CreateApplication("Не вдалося залогінитись", $"Користувача не було знайдено по username: {command.Username} або email: {command.Email}"));
        }

        return userResult;
    }
}