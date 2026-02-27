using Identity.Domain.Aggregates;
using Identity.Domain.Entities;
using Shared.Abstractions;
using Shared.Result;

namespace Identity.Infrastructure.Repositories;

public interface IUserRepository 
{
    Task<Result> AddUserAsync(User user, CancellationToken cancellationToken);
    Task<Result<User>> GetUserBySpecAsync(Specification<User> specification, CancellationToken cancellationToken); 
    Task<Result<User>> GetUserWithRefreshTokenBySpecAsync(Specification<User> userSpec, Specification<RefreshToken> refreshTokenSpec, CancellationToken cancellationToken); 
}