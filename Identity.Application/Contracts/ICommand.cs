using MediatR;

namespace Identity.Application.Contracts;

public interface ICommand :  IRequest { }
public interface ICommand<TResponse> : IRequest<TResponse> { }