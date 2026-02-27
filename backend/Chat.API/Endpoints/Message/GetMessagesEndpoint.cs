using Chat.Application.DTO;
using Chat.Application.Queries.GetMessage;
using FastEndpoints;
using MediatR;
using Shared.Abstractions;

namespace Chat.API.Endpoints.Message;

public class GetMessagesEndpoint : Endpoint<GetMessageQuery>
{
    private readonly IMediator _mediator;

    public GetMessagesEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override void Configure()
    {
        Get("/api/v1/messages");
    }

    public override async Task HandleAsync(GetMessageQuery req, CancellationToken ct)
    {
        var query = new GetMessageQuery()
        {
            ChatId = req.ChatId,
            Page = req.Page,
            PageSize = req.PageSize
        };
        
        var result = await _mediator.Send(query, ct);
        if (result.IsFailure)
        {
            var errorResponse = BaseResponse.CreateError(result.Error!, "Виникли помилки(-а) під час отримання повідомленнь");
            await Send.ResponseAsync(errorResponse,400, ct);
            return;
        }
        
        var successResponse = BaseResponse<PaginationList<MessageDto>>.CreateSuccess("Повідомлення успішно створене", result.Value!);
        await Send.ResponseAsync(successResponse,200, ct);
    }
}