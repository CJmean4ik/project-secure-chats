using MediatR;

namespace Identity.Application.Contracts;

public interface ICommand : IBaseCommand, IRequest { }
public interface ICommand<TResponse> : IBaseCommand, IRequest<TResponse> { }
public interface IBaseCommand { }