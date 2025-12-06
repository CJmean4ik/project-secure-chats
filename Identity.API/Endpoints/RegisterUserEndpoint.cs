using FastEndpoints;
using Identity.API.Requests;
using Identity.API.Responses;
using Identity.Application.Auth.RegisterUser;
using MediatR;
using Shared.Errors;

namespace Identity.API.Endpoints;

public class RegisterUserEndpoint : Endpoint<RegisterUserRequest, BaseResponse>
{
    private readonly IMediator _mediator;

    public RegisterUserEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("api/v1/user/register");
        AllowAnonymous();
    }

    public override async Task HandleAsync(RegisterUserRequest req, CancellationToken ct)
    {
        var command = new RegisterUserCommand(
            req.Username,
            req.Password,
            req.Email,
            req.PublicKeyEncryption,
            req.PublicKeySigning,
            req.FirstName,
            req.MiddleName,
            req.LastName);

        var result = await _mediator.Send(command, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки під час створення користувача");
            await Send.ResponseAsync(errorResponse,400, ct);
        }
        
        var successResponse = BaseResponse.CreateSuccess("Акаунт успішно створений");
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}