using Identity.Application.Services;
using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Context;
using Identity.Infrastructure.Encryption.Password;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.UnitOfWork;
using Identity.Infrastructure.UoW;
using Shared.Abstractions;
using Shared.Commands;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;
using Shared.UnitOfWork;

namespace Identity.Application.Commands.RegisterUser;

public class RegisterUserHandler : ICommandHandler<RegisterUserCommand, Result>
{
    private readonly IUserRepository _userRepository;
    private readonly IPaswordHasher _passwordHasher;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly CookieService _cookieService;

    public RegisterUserHandler(IUserRepository userRepository, IPaswordHasher passwordHasher, IIdentityUnitOfWork unitOfWork, CookieService cookieService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _cookieService = cookieService;
    }

    public async Task<Result> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var userResult = await GetUserByUsernameOrEmailAsync(request, cancellationToken);
        if (userResult.IsFailure)
        {
            return userResult;
        }
        
        var createResult  = CreateUserContactData(request);
        if (createResult.IsFailure)
        {
            return createResult;
        }
        var email = createResult.Value.Email;
        var fullName = createResult.Value.FullName;
        
        var hashedPassword = _passwordHasher.HashPassword(request.Password).Value!;
        var createUserResult = User.Create(request.Username, hashedPassword, email, fullName, request.PublicKeyEncryption, request.PublicKeySigning);
        if (createUserResult.IsFailure)
        {
            return createUserResult;
        }

        var user = createUserResult.Value!;
        var initializeResult = _cookieService.InitializeAuthenticationTokens(user, out string jwtToken, out string refreshToken);
        if (initializeResult.IsFailure)
        {
            return initializeResult;
        }

        await _userRepository.AddUserAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        var setResult = _cookieService.SetAuthenticationTokensInCookies(jwtToken, refreshToken);
        if (setResult.IsFailure)
        {
            return setResult;
        }
        
        return Result.Success();
    }
    
    private async Task<Result> GetUserByUsernameOrEmailAsync(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var spec = GetSpecByUserNameOrEmail(command);
        if (spec == null)
        {
            return Result.Failure(ErrorBuilder.CreateApplication("Не вдалося створити аккаунт", "Не вдалося отримати юзера по username або email"));
        }
        
        var userResult = await _userRepository.GetUserWithRefreshTokenBySpecAsync(spec, RefreshToken.Specs.GetIsActiveSpecification(), cancellationToken);
        if (userResult.IsSuccess)
        {
            return Result.Failure(ErrorBuilder.CreateApplication("Не вдалося створити аккаунт", $"Користувач за таким username: {command.Username} або email: {command.Email} вже існує"));
        }

        return Result.Success();
    }

    private Specification<User>? GetSpecByUserNameOrEmail(RegisterUserCommand command)
    {
        Specification<User>? spec = null;
        
        if (!string.IsNullOrWhiteSpace(command.Email))
        {
            var email = Email.Create(command.Email);
            if (email.IsSuccess)
            {
                spec = User.Specs.GetByEmailSpecification(email.Value!);
            }
        }
        
        if (!string.IsNullOrWhiteSpace(command.Username))
        {
            var userSpec = User.Specs.GetUsernameSpecification(command.Username);
            spec = spec is null ? userSpec : spec.Or(userSpec);
        }

        return spec;
    }
        
    private Result<(FullName FullName, Email Email)> CreateUserContactData(RegisterUserCommand command)
    {
        var fullnameResult = FullName.Create(command.FirstName, command.LastName, command.MiddleName);
        if (fullnameResult.IsFailure)
        {
            return fullnameResult.MapTo<(FullName FullName, Email email)>();
        }
        
        var emailResult = Email.Create(command.Email);
        if (emailResult.IsFailure)
        {
            return emailResult.MapTo<(FullName FullName, Email email)>();
        }
        
        var email = emailResult.Value!;
        var fullName = fullnameResult.Value!;
        return Result<(FullName FullName, Email email)>.Success((fullName, email));
    }
    
}