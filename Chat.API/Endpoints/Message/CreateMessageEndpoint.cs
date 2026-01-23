using Chat.API.Preprocessors;
using Chat.API.Requests;
using Chat.Application.Commands.CreateMessage;
using Chat.Application.DTO;
using FastEndpoints;
using Identity.Application.Contracts;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints.Message;

public class CreateMessageEndpoint : Endpoint<CreateMessageRequest>
{
    private readonly IMediator _mediator;
    private readonly IUserGuardContext _guard;
    public CreateMessageEndpoint(IMediator mediator, IUserGuardContext guard)
    {
        _mediator = mediator;
        _guard = guard;
    }

    public override void Configure()
    {
        Post("/api/v1/message");
        PreProcessors(new CsrfPreprocess<CreateMessageRequest>(_guard));
    }

    public override async Task HandleAsync(CreateMessageRequest req, CancellationToken ct)
    {
        var query = new CreateMessageCommand()
        {
            ChatId = req.ChatId,
            CipherText = req.CipherText,
            Nonce = req.Nonce,
            Signature = req.Signature,
        };
        
        var result = await _mediator.Send(query, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час створення повідомлення");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse<MessageDto>.CreateSuccess("Повідомлення успішно створене", result.Value!);
        await Send.ResponseAsync(successResponse,200, ct);
    }
}