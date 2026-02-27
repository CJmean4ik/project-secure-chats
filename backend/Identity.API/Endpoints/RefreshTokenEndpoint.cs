using FastEndpoints;
using Identity.API.Preprocessors;
using Identity.Application.Commands.RT;
using Identity.Infrastructure.Guards;
using Identity.Infrastructure.Options;
using MediatR;
using Microsoft.Extensions.Options;
using Shared.Abstractions;

namespace Identity.API.Endpoints;

public class RefreshTokenEndpoint : EndpointWithoutRequest
{
    private readonly IMediator _mediator;
    private readonly GuardOptions _guardOptions;
    private readonly UserGuard _guard;
    
    public RefreshTokenEndpoint(IMediator mediator, IOptions<GuardOptions> guardOptions, UserGuard guard)
    {
        _mediator = mediator;
        _guard = guard;
        _guardOptions = guardOptions.Value;
    }

    public override void Configure()
    {
        Post("api/v1/user/refresh");
        Throttle(hitLimit: 30, durationSeconds: 60, _guardOptions.DeviceIdName);
        PreProcessors(new CsrfPreprocess(_guard));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(), ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки під час оновлення доступу");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse.CreateSuccess();
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}