using Shared.Result;

namespace Identity.Application.Contracts;

public interface IQueryHandler<in TCommand>
{
    Task<Result> HandleAsync(TCommand query, CancellationToken cancellationToken);
}

public interface IQueryHandler<in TCommand, TResponse>
    where TCommand : IQuery<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TCommand query, CancellationToken cancellationToken);
}