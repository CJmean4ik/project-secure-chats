using Chat.Application.Commands.ToggleMuteChat;
using Chat.Application.Commands.TogglePinChat;
using FastEndpoints;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints;

public class ToggleMuteChatEndpoint : EndpointWithoutRequest
{
    private readonly IMediator _mediator;

    public ToggleMuteChatEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Put("/api/v1/chat/{chatId}/toggle/mute");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var query = new ToggleMuteChatCommand() { ChatId = Route<Guid>("chatId") };
        
        var result = await _mediator.Send(query, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час зміні звуку в чату");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse.CreateSuccess("Звук успішно змінено");
        await Send.ResponseAsync(successResponse,200, ct);
    }
}