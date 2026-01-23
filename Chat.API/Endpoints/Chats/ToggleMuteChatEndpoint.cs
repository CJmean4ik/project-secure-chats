using Chat.API.Preprocessors;
using Chat.Application.Commands.ToggleMuteChat;
using FastEndpoints;
using Identity.Application.Contracts;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints.Chats;

public class ToggleMuteChatEndpoint : EndpointWithoutRequest
{
    private readonly IMediator _mediator;
    private readonly IUserGuardContext _guard;
    public ToggleMuteChatEndpoint(IMediator mediator, IUserGuardContext guard)
    {
        _mediator = mediator;
        _guard = guard;
    }

    public override void Configure()
    {
        Put("/api/v1/chat/{chatId}/toggle/mute");
        PreProcessors(new CsrfPreprocess<EmptyRequest>(_guard));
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