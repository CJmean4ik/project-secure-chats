using Chat.API.Requests;
using Chat.Application.Commands.TogglePinChat;
using FastEndpoints;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Abstractions;

namespace Chat.API.Endpoints;

public class TogglePinChatEndpoint : EndpointWithoutRequest
{
    private readonly IMediator _mediator;

    public TogglePinChatEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Put("/api/v1/chat/{chatId}/toggle/pin");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var query = new TogglePinChatCommand() { ChatId = Route<Guid>("chatId") };
        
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