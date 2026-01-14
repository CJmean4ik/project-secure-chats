using FastEndpoints;
using Identity.API.Requests;
using Identity.Application.Commands.Login;
using Identity.Infrastructure.Options;
using MediatR;
using Microsoft.Extensions.Options;
using Shared.Abstractions;

namespace Identity.API.Endpoints;

public class LoginEndpoint : Endpoint<LoginRequest>
{
    private readonly IMediator _mediator;
    private readonly GuardOptions _guardOptions;

    public LoginEndpoint(IMediator mediator, IOptions<GuardOptions> guardOptions)
    {
        _mediator = mediator;
        _guardOptions = guardOptions.Value;
    }

    public override void Configure()
    {
        Post("api/v1/user/login");
        AllowAnonymous();
        Throttle(hitLimit: 10, durationSeconds: 300, _guardOptions.DeviceIdName);
    }

    public override async Task HandleAsync(LoginRequest request, CancellationToken ct)
    {
        var command = new LoginCommand(request.Username, request.Email, request.Password);
        var result = await _mediator.Send(command, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки під час входу в акаунт");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse.CreateSuccess();
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}