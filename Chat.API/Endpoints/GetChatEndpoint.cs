using Chat.API.Requests;
using Chat.API.Validators;
using Chat.Application.DTO;
using Chat.Application.Queries.GetChat;
using FastEndpoints;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints;

public class GetChatEndpoint : Endpoint<GetChatListRequest>
{
    private readonly IMediator _mediator;

    public GetChatEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/chat/list");
    }

    public override async Task HandleAsync(GetChatListRequest req, CancellationToken ct)
    {
        var query = new GetChatQuery
        {
            Page = req.Page,
            PageSize = req.PageSize
        };
        
        var result = await _mediator.Send(query, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час отримання чатів");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse<PaginationList<ChatDto>>.CreateSuccess("Чати успішно отриманні", result.Value!);
        await  Send.ResponseAsync(successResponse,200, ct);
    }
}