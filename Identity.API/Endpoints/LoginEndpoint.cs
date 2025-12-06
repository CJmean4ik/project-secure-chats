using FastEndpoints;
using Identity.API.Requests;
using Identity.API.Responses;
using Identity.Application.Auth.Login;
using MediatR;

namespace Identity.API.Endpoints;

public class LoginEndpoint : Endpoint<LoginRequest>
{
    private readonly IMediator _mediator;

    public LoginEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("api/v1/user/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRequest request, CancellationToken ct)
    {
        var command = new LoginCommand(request.Username, request.Email, request.Password);
        var result = await _mediator.Send(command, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки під час входу в акаунт");
            await Send.ResponseAsync(errorResponse,400, ct);
        }
        
        var successResponse = BaseResponse.CreateSuccess();
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}