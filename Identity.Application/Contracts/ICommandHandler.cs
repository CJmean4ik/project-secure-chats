using Shared.Result;

namespace Identity.Application.Contracts;

public interface ICommandHandler<in TCommand>
{ 
    Task HandleAsync(TCommand command, CancellationToken cancellationToken);   
}

public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<TResponse> HandleAsync(TCommand command, CancellationToken cancellationToken);
}