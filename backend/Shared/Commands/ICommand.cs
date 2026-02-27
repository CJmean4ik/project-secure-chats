using MediatR;

namespace Shared.Commands;

public interface ICommand :  IRequest { }
public interface ICommand<TResponse> : IRequest<TResponse> { }