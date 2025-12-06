using MediatR;

namespace Identity.Application.Contracts;

public interface IQuery<TResponse> : IRequest<TResponse> { }
