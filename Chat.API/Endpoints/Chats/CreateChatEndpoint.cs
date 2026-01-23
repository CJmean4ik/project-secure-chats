using Chat.API.Requests;
using Chat.Application.Commands.CreateChat;
using Chat.Application.DTO;
using FastEndpoints;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints.Chats;

public sealed class CreateChatEndpoint : Endpoint<CreateChatRequest, BaseResponse>
{
    private readonly IMediator _mediator;

    public CreateChatEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Post("/api/v1/chat/create");
    }

    public override async Task HandleAsync(CreateChatRequest req, CancellationToken ct)
    {
        var createChatCommand = new CreateChatCommand(req.RecipientId, req.RecipientName, req.CreatorName);
        var result = await _mediator.Send(createChatCommand, ct);
        
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час створення чату");
            await Send.ResponseAsync(errorResponse,400, ct);
        }
        
        var successResponse = BaseResponse<ChatDto>.CreateSuccess("Чат успішно створенний", result.Value!);
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}