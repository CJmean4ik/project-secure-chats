using Shared.Result;

namespace Identity.Application.Contracts;

public interface ICommandHandler<in TQuery, TResponse> 
    where TQuery : IQuery<TResponse>
{ 
    Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken);   
}