using MediatR;

namespace Shared.Queries;

public interface IQuery<TResponse> : IRequest<TResponse> { }
