using Identity.Domain.Aggregates;
using Shared.Repositories;

namespace Identity.Infrastructure.Repositories;

public interface IUserRepository : IReadRepository<User> { }