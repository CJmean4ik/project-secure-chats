using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Logout;

public class LogoutHandler : IQueryHandler<LogoutQuery, Result>
{
    public Task<Result> HandleAsync(LogoutQuery query, CancellationToken cancellationToken)
    {
        //TODO LogoutHandler
        throw new NotImplementedException();
    }
}