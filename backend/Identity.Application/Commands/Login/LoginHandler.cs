using Identity.Application.Services;
using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Encryption.Password;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.JWT;
using Identity.Infrastructure.Options;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.UnitOfWork;
using Microsoft.Extensions.Options;
using Shared.Abstractions;
using Shared.Commands;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;
using Shared.UnitOfWork;

namespace Identity.Application.Commands.Login;

public class LoginHandler : ICommandHandler<LoginCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IPaswordHasher _passwordHasher;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly CookieService _cookieService;

    public LoginHandler(IPaswordHasher passwordHasher, 
        UserGuard userGuard,
        IJwtProvider<User> jwtProvider,
        IOptions<CookiesOptions> cookiesOptions,
        IUserRepository userRepository,
        IIdentityUnitOfWork unitOfWork, 
        CookieService cookieService)
    {
        _passwordHasher = passwordHasher;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _cookieService = cookieService;
    }

    public async Task<Result> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var userResult  = await GetUserByUsernameOrEmailAsync(command, cancellationToken);
        if (userResult.IsFailure) return userResult;
        
        var user = userResult.Value!;
        var mathResult = _passwordHasher.DoesPasswordMath(command.Password, user.PasswordHash);
        if (mathResult.IsFailure)
        {
            var res = user.IncreaseFailureCount();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            return res.IsFailure ? res : mathResult;
        }
        user.SuccessLogin();
        
        var initResult = _cookieService.InitializeAuthenticationTokens(user, out var jwtToken, out var refreshToken);
        if (initResult.IsFailure) return initResult;
        
        var setResult = _cookieService.SetAuthenticationTokensInCookies(jwtToken, refreshToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        if (setResult.IsFailure) return setResult;
        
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
        
        var userResult = await _userRepository.GetUserWithRefreshTokenBySpecAsync(spec,  RefreshToken.Specs.GetIsActiveSpecification(), cancellationToken);
        if (userResult.IsFailure)
        {
            return Result<User>.Failure(ErrorBuilder.CreateApplication("Не вдалося залогінитись", $"Користувача не було знайдено по username: {command.Username} або email: {command.Email}"));
        }
        
        var user = userResult.Value!;
        if (user.BlockedUntil > DateTime.UtcNow && user.IsBlocked)
        {
            return Result<User>.Failure(ErrorBuilder.CreateInfrastructure("Користувач знайдений але заблокований", $"Користувач був знайдений в базі, проте він заблокований через перевищену кількість невдалих спроб ведення паролю. Блокування закінчиться {user.BlockedUntil:dd.MM.yyyy HH:mm}"));
        }

        return userResult;
    }
}