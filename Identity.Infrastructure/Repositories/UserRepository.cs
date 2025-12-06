using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Identity.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Result;

namespace Identity.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IdentityDbContext  _context;

    public UserRepository(IdentityDbContext context)
    {
        _context = context;
    }

    public async Task<Result> AddUserAsync(User user, CancellationToken cancellationToken)
    {
        await _context.Users.AddAsync(user, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<User>> GetUserBySpecAsync(Specification<User> specification, CancellationToken cancellationToken)
    {
        return await GetInnerUserBySpecificationAsync(specification, cancellationToken);
    }

    public async Task<Result<User>> GetUserWithRefreshTokenBySpecAsync(Specification<User> userSpec, Specification<RefreshToken> refreshTokenSpec, CancellationToken cancellationToken)
    {
        var userResult = await GetInnerUserBySpecificationAsync(userSpec, cancellationToken);
        if (userResult.IsFailure)
        {
            return userResult;
        }
        var user = userResult.Value!;

        var refreshTokens = await _context.RefreshTokens.Where(refreshTokenSpec.ToExpression()).ToListAsync(cancellationToken);
        
        _context.Entry(user)
            .Collection(c => c.RefreshTokens)
            .CurrentValue = refreshTokens;
        
        return Result<User>.Success(user);
    }

    private async Task<Result<User>> GetInnerUserBySpecificationAsync(Specification<User> specification, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(specification.ToExpression(),cancellationToken);
        if (user == null)
        {
            return Result<User>.Failure(ErrorBuilder.CreateInfrastructure("Не вдалося знайти користувача", "Користувач по специфікації не був знайдений"));
        }

        if (user.BlockedUntil > DateTime.UtcNow && user.IsBlocked == true)
        {
            return Result<User>.Failure(ErrorBuilder.CreateInfrastructure("Користувач знайдений", "Користувач був знайдений в базі, проте він заблокований через перевищу кількість невдалих спроб"));
        }
        
        return Result<User>.Success(user);
    }
}