using FastEndpoints;
using Identity.Application.Commands.Logout;
using MediatR;
using Shared.Abstractions;

namespace Identity.API.Endpoints;

public class LogoutEndpoint : EndpointWithoutRequest
{
    private readonly IMediator _mediator;

    public LogoutEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("api/v1/user/logout");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await _mediator.Send(new LogoutCommand(), ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки під час виходу з аккаунту користувача");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse.CreateSuccess();
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}